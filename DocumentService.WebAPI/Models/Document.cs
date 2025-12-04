using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;

namespace DocumentService.WebAPI.Models
{
    public class Document
    {
        public string Title { get; set; }
        public int Size { get; set; }
        public string Format { get; set; }
    }
}