using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface IDeviceService
{
    List<Device> GetAll();
    Device? Get(int id);
    Device? GetBySerial(string serialNo);
    bool Add(Device device);
    void Delete(int id);
    Task<bool> SendCommand(int id, string command);
    void SetStatus(string serialNo, bool isOn);
}
