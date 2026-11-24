using System;
using System.Collections.Generic;
using System.Text;

namespace Logowanie
{
    public class Session
    {
        public string Token { get;}
        public DateTime? ExpiresAt { get; }
        public Session(string token, DateTime? expiresAt = null)
        {
            Token = token;
            ExpiresAt = expiresAt;
        }
        public bool IsExpired =>ExpiresAt.HasValue && DateTime.UtcNow >= ExpiresAt.Value;
    }
}
