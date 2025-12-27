using DBlayer.SAP;
using System.Data;

namespace BusinessLogic.SAP
{
    public class CompanyMaster
    {

        private readonly CompanyMasterData _compData;

        public CompanyMaster(CompanyMasterData compData)
        {
            _compData = compData;
        }

        public DataTable BindCompanyname()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindCompanynamedata();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindPort()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindPort();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindAccount()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindAccount();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindSegments()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindSegments();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable UserSign()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.UserSign();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable UserSignMis()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.UserSignMis();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindDebitNoteCardName(string Action)
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindDebitNoteCardName(Action);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindUserName(string Action)
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindUserName(Action);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindBalance_confirmationCardName()
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindBalance_confirmationCardName();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable BindObjectType(string Actions)
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.BindObjectType(Actions);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable CardCodeAndGroupName(string Levels)
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.CardCodeAndGroupName(Levels);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable CardCodeAndBplID(string Action)
        {
            DataTable dtCompany = new DataTable();

            try
            {
                dtCompany = _compData.CardCodeAndBplID(Action);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtCompany;
        }

        public DataTable GetAccounts()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.GetAccounts();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindECode()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.BindECode();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindRate()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.BindRate();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindCardCode()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.BindCardCode();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindItemsGroupName()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.BindItemsGroupName();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindTC()
        {
            DataTable dtAccount = new DataTable();
            try
            {
                dtAccount = _compData.BindTC();   // DAL call
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return dtAccount;
        }

        public DataTable BindBuyerID()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _compData.BindBuyerID();
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
            }
            return dt;
        }

        public DataTable BindStyle(string BuyerID)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _compData.BindStyle(BuyerID);
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
            }
            return dt;
        }

        public DataTable BindKeyNumber(string StyleID)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _compData.BindKeyNumber(StyleID);
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
            }
            return dt;
        }

        public DataTable BindGroupdName(string CardName)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _compData.BindGroupdName(CardName);
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
            }
            return dt;
        }
        public DataTable BindCardName()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _compData.BindCardName();
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.Message.ToString());
            }
            return dt;
        }
    }
}
