using MqttPanel.Business.Mqtt;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Services;

public class DeviceService(IRepository<Device> repo, IMqttPublisher mqtt) : IDeviceService
{
    public List<Device> GetAll() => repo.GetAll();

    public Device? Get(int id) => repo.GetById(id);

    public Device? GetBySerial(string serialNo) => repo.Find(d => d.SerialNo == serialNo).FirstOrDefault();

    public bool Add(Device device)
    {
        if (GetBySerial(device.SerialNo) != null) return false;
        device.IsOn = false; // Durumu sadece cihazın kendisi bildirir
        repo.Add(device);
        return true;
    }

    public void Delete(int id) => repo.Delete(id);

    public async Task<bool> SendCommand(int id, string command)
    {
        var device = Get(id);
        if (device == null) return false;
        await mqtt.PublishAsync($"devices/{device.SerialNo}/commands", command);
        return true;
    }

    public void SetStatus(string serialNo, bool isOn)
    {
        var device = GetBySerial(serialNo);
        if (device == null) return;
        device.IsOn = isOn;
        repo.Update(device);
    }
}
