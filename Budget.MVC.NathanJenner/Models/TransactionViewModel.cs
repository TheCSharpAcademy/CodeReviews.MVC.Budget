using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Budget.MVC.NathanJenner.Models;

public class TransactionViewModel
{
    public TransactionModel TransactionModel { get; set; } = new TransactionModel();
    public IEnumerable<TransactionModel> Transactions { get; set; } = new List<TransactionModel>();
    public string SearchString { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public IEnumerable<SelectListItem> CategoryList { get; set; } = new List<SelectListItem>();
}