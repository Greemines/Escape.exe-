using System.Media;
using System.Text;

namespace EscapeExe;

public static class GameSounds
{
    private const int SampleRate = 22050;

    public static void Correct()
    {
        Play(new[] { (660, 90), (880, 160) });
    }

    public static void Wrong()
    {
        Play(new[] { (220, 200) });
    }

    public static void Hint()
    {
        Play(new[] { (520, 80), (0, 40), (700, 120) });
    }

    public static void Penalty()
    {
        Play(new[] { (300, 120), (200, 120), (140, 260) });
    }

    public static void Alarm()
    {
        Play(new[] { (880, 120), (0, 60), (880, 120), (0, 60), (880, 160) });
    }

    public static void Escape()
    {
        Play(new[] { (523, 110), (659, 110), (784, 110), (1047, 300) });
    }

    public static void GameOver()
    {
        Play(new[] { (392, 180), (330, 180), (262, 400) });
    }

    private static void Play((int Frequency, int Duration)[] notes)
    {
        try
        {
            byte[] wav = BuildWav(notes);
            SoundPlayer player = new SoundPlayer(new MemoryStream(wav));
            player.Play();
        }
        catch
        {
        }
    }

    private static byte[] BuildWav((int Frequency, int Duration)[] notes)
    {
        List<short> samples = new List<short>();

        foreach ((int Frequency, int Duration) note in notes)
        {
            int count = SampleRate * note.Duration / 1000;
            for (int i = 0; i < count; i++)
            {
                double fade = Math.Min(1.0, Math.Min(i, count - i) / 200.0);
                double value = note.Frequency == 0 ? 0 : Math.Sin(2 * Math.PI * note.Frequency * i / SampleRate);
                samples.Add((short)(value * fade * 9000));
            }
        }

        int dataSize = samples.Count * 2;

        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream);

        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataSize);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(SampleRate);
        writer.Write(SampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataSize);

        foreach (short sample in samples)
        {
            writer.Write(sample);
        }

        writer.Flush();
        return stream.ToArray();
    }
}