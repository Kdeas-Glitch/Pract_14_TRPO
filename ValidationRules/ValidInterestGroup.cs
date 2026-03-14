using Pract_12.Data;
using Pract_12.Service;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract_12.ValidationRules
{
    public class ValidInterestGroup : ValidationRule
    {
        public InterestGroupService service { get; set; } = new();
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string text = "";
            ObservableCollection<InterestGroup> st = service.InterestGroups;
            var input = (value ?? "").ToString().Trim();
            for (int i = 0; i < input.Count(); i++)
            {
                if (!Char.IsUpper(input[i]))
                {
                    text += Char.ToLower(input[i]);
                }
                else
                {
                    text += input[i];
                }
            }
            foreach (var a in st)
            {
                string text2 = "";
                for (int i = 0; i < a.Title.Count(); i++)
                {
                    if (!Char.IsUpper(a.Title[i]))
                    {
                        text2 += Char.ToLower(a.Title[i]);
                    }
                    else
                    {
                        text2 += a.Title[i];
                    }
                }
                if (text == text2)
                {
                    return new ValidationResult(false, "Нужен оригинальный логин");
                }
            }
            return ValidationResult.ValidResult;
        }
    }
}
