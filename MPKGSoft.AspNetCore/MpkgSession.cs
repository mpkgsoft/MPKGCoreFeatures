using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
namespace MPKGSoft.AspNetCore
{
    public class MpkgSession
    {
        private byte[]? _idValue;
        private ISession _session;
        internal MpkgSession(ISession session)
        {
            _session = session;
        }

        public bool IsLoggedIn { get => _session.TryGetValue(SessionKeys.UserId, out _idValue); }

        public long UserId { get => GetLong(SessionKeys.UserId); }

        public string UserName { get => GetString(SessionKeys.UserName); }

        public string UserFullName { get => GetString(SessionKeys.UserFullName); }

        public string UserProfileImageUrl { get => GetString(SessionKeys.UserProfileImageUrl); }

        public long UserLoginId { get => GetLong(SessionKeys.UserLoginId); }

        public string SessionId { get => _session.Id; }

        public T? Get<T>(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }

        public void Set<T>(string key, T value)
        {
            _session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public string GetString(string key)
        {
            var value = _session.GetString(key);
            return value == null ? String.Empty : value;
        }

        public void SetString(string key, string value)
        {
            _session.SetString(key,value);
        }

        public long GetLong(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(long): Convert.ToInt64(value);
        }

        public void SetLong(string key, long value)
        {
            _session.SetString(key, value.ToString());
        }

        public int GetInt(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(int) : Convert.ToInt32(value);
        }

        public void SetInt(string key, int value)
        {
            _session.SetString(key, value.ToString());
        }

        public DateTime GetDateTime(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(DateTime) : Convert.ToDateTime(value);
        }

        public void SetDateTime(string key, DateTime value)
        {
            _session.SetString(key, value.ToString());
        }

        public bool GetBoolean(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(bool) : Convert.ToBoolean(value);
        }

        public void SetBoolean(string key, bool value)
        {
            _session.SetString(key, value.ToString());
        }

        public double GetDouble(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(Double) : Convert.ToDouble(value);
        }

        public void SetDouble(string key, double value)
        {
            _session.SetString(key, value.ToString());
        }

        public decimal GetDecimal(string key)
        {
            var value = _session.GetString(key);
            return value == null ? default(decimal) : Convert.ToDecimal(value);
        }

        public void SetDecimal(string key, decimal value)
        {
            _session.SetString(key, value.ToString());
        }

        public void Remove(string key)
        {
            _session.Remove(key);
        }
    }
}