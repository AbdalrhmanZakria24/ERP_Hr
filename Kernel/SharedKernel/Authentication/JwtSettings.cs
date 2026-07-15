using System;
using System.Collections.Generic;
using System.Text;

namespace Kernel.SharedKernel.Authentication
{
    internal class JwtSettings
    {
        public const string SectionName = "JWT";

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public string Key { get; set; } = string.Empty;

        public int ExpireMinutes { get; set; }
    }
}
