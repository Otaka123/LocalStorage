using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.Persistence.Dispose
{
    public class ControlledAccessFileStream : FileStream
    {
        private readonly Action _onDispose;

        public ControlledAccessFileStream(
            string path,
            FileMode mode,
            FileAccess access,
            FileShare share,
            int bufferSize,
            FileOptions options,
            Action onDispose)
            : base(path, mode, access, share, bufferSize, options)
        {
            _onDispose = onDispose;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _onDispose?.Invoke();
        }
    }
}
