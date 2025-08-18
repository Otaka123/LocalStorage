using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Application.Features.Commands.Maintenance
{
    public record CleanUpTempFilesCommand(TimeSpan OlderThan) : IRequest;

}
