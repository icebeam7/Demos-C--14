public class Buffer
{
    public delegate bool BufferProcessor(
        ref readonly Span<byte> buffer, 
        out int processed);

    public BufferProcessor process = (ref readonly buf, out processed) =>
    {
        processed = 0;
        for (int i = 0; i < buf.Length; i++)
        {
            if (buf[i] == 0) break;
            processed++;
        }
        return processed > 0;
    };    
}