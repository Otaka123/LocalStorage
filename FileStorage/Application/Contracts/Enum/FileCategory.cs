using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Contracts.Enum
{
    public enum FileCategory
    {
        Image=0,
        Video=1,
        Audio=2,
        Material=3, // Word, Excel, PDF, PowerPoint
        Archive=4,
        Text=5,
        Attachment=6,
        Thumbnail=7,
        Data =8, // JSON, XML, CSV
        unknown= 9,
        certificate = 10,

    }



}
