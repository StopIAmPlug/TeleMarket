namespace TeleMarket.Services
{
    public class UserState
    {
        public Core.Enums.UserStateType State { get; set; }
        public Dictionary<string, object> Data { get; set; } = new();
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class StateService
    {
        private readonly Dictionary<long, UserState> _userStates = new();

        public void SetState(long userId, Core.Enums.UserStateType state, Dictionary<string, object>? data = null)
        {
            if (!_userStates.ContainsKey(userId))
            {
                _userStates[userId] = new UserState();
            }

            _userStates[userId].State = state;
            _userStates[userId].Data = data ?? new Dictionary<string, object>();
            _userStates[userId].LastUpdated = DateTime.UtcNow;
        }

        public UserState? GetState(long userId)
        {
            return _userStates.ContainsKey(userId) ? _userStates[userId] : null;
        }

        public void ClearState(long userId)
        {
            if (_userStates.ContainsKey(userId))
            {
                _userStates.Remove(userId);
            }
        }

        public void UpdateStateData(long userId, string key, object value)
        {
            if (_userStates.ContainsKey(userId))
            {
                _userStates[userId].Data[key] = value;
                _userStates[userId].LastUpdated = DateTime.UtcNow;
            }
        }

        public T? GetStateData<T>(long userId, string key)
        {
            if (_userStates.ContainsKey(userId) && _userStates[userId].Data.ContainsKey(key))
            {
                return (T)_userStates[userId].Data[key];
            }
            return default;
        }
    }
}