#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class Donation
{
    public int DonationId { get; set; }

    public int DonorUserId { get; set; }

    public decimal? Amount { get; set; }

    public DateTime DonationDate { get; set; }

    public string Type { get; set; }

    public string Status { get; set; }

    public string Notes { get; set; }

    public virtual User DonorUser { get; set; }
}