using ToDo.API.DTOs.Status;
using ToDo.API.Models;

namespace ToDo.API.Service.Status
{
    public interface IStatusService
    {
        StatusItem Add(CreateStatusDto item);
        IEnumerable<StatusItem> GetAll();
        StatusItem? Find(int id_status);
        StatusItem? Remove(int id_status);
        StatusItem? Update(int id_status, UpdateStatusDto item);
    }
}
