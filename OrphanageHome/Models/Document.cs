#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class Document
{
    public int DocumentId { get; set; }

    public string EntityType { get; set; }

    public int EntityId { get; set; }

    public string FileName { get; set; }

    public string StorageKey { get; set; }

    public DateTime UploadedAt { get; set; }
}