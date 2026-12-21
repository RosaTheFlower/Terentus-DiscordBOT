namespace Terentus.Data.Entities;

public class TbServer
{
    public long Id { get; set; }
    public ulong ServerId { get; set; }
    public string ServerName { get; set; } = string.Empty;
    public int? ServerUsers { get; set; }
    public ulong ServerOwnerId { get; set; }
    public bool ServerSwitch { get; set; } = true;
    public DateTime ServerRegisterTime { get; set; }
}