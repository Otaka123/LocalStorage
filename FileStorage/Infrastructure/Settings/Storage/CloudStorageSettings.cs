using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Settings.Storage
{
    public class CloudStorageSettings
    {
        public string Provider { get; set; } = "AWS";
        public string BucketName { get; set; } = default!;
        public string AccessKey { get; set; } = default!;
        public string SecretAccessKey { get; set; } = default!;
        public string Region { get; set; } = "us-east-1";
        public string ServiceURL { get; set; } = default!;
    }
}
