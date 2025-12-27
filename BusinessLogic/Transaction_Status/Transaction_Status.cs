using DBlayer.Custom_DB;
using EntityClass;
using System.Data;

namespace BusinessLogic.Transfer_Status
{
    public class Transaction_Status
    {
        private readonly Transaction_StatusData Data;

        public Transaction_Status(Transaction_StatusData data)
        {
            Data = data;
        }

        public async Task<DataTable> GetTrancationDetail(Transaction_StatusEntity Entity)
        {
            return await Data.GetTrancationDetail(Entity);
        }

        public async Task<DataTable> BindMessage(Transaction_StatusEntity Entity)
        {
            return await Data.BindMessage(Entity);
        }
    }
}
