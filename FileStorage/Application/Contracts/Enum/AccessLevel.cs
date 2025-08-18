using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Enum
{
    public enum AccessLevel
    {
        [Description("لا يوجد وصول")]
        None = 0,
        [Description("قراءة فقط")]
        Read = 1,
        [Description("قراءة وكتابة")]
        Write = 2,
        [Description("تحكم كامل")]
        FullControl = 3,
       

    }
}
