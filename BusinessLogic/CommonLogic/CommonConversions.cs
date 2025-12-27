namespace CommonLogic
{
    public class CommonConversions
    {
        public static string ConvertStringToFixedFloat(string str, int round)
        {
            float val = 0;
            str = str.Trim();
            if (str != "")
                val = Convert.ToSingle(str);

            string fixDigi = string.Concat(Enumerable.Repeat("0", round));
            if (round > 0)
                return val.ToString(("#######." + fixDigi));
            else
                return val.ToString("#######");
        }

        public static DateTime ConvertStringToDate(string str)
        {
            DateTime val = new DateTime();
            try
            {
                if (str != "")
                    val = Convert.ToDateTime(str);
            }
            catch
            {

            }

            return val;
        }

        public static int ConvertStringToInt(string str)
        {
            int val = 0;
            try
            {
                if (str != "")
                    val = Convert.ToInt32(str);
            }
            catch
            {

            }

            return val;
        }

        public static float ConvertStringToFloat(string str)
        {
            float val = 0;
            try
            {
                if (str != "")
                    val = Convert.ToSingle(str);
            }
            catch
            {

            }

            return val;
        }

        public static Boolean ConvertStringToBoolean(string str)
        {
            Boolean val = false;
            try
            {
                if (str != "")
                    val = Convert.ToBoolean(str == "1" ? true : false);
            }
            catch
            {

            }

            return val;
        }

        public static byte[] String_To_Bytes2(string strInput)
        {
            int numBytes = (strInput.Length) / 2;

            byte[] bytes = new byte[numBytes];

            for (int x = 0; x < numBytes; ++x)
            {
                bytes[x] = Convert.ToByte(strInput.Substring(x * 2, 2), 16);
            }

            return bytes;
        }

        public string Fmt2(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            if (decimal.TryParse(value.ToString(), out var d))
                return d.ToString("N2");      // "1,234.56"
            return value.ToString();
        }
    }
}
