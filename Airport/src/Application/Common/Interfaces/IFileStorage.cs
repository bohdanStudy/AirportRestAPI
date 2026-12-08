using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common.Interfaces
{
    public interface IFileStorage
    {
        Task UploadAsync(Stream stream, string path, CancellationToken cancellationToken);
    }
}
