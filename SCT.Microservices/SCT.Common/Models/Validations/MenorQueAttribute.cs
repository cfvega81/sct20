using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models.Validations;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
public class MenorQueAttribute : ValidationAttribute
{
	private string property;

	public MenorQueAttribute(string property)
	{
		this.property = property;
	}

	protected override ValidationResult IsValid(object value, ValidationContext validationContext)
	{
		object compareValue = validationContext.ObjectInstance.GetType().GetProperty(property)!.GetValue(validationContext.ObjectInstance);
		bool isValid = false;
		if (value is int)
		{
			isValid = (int)value < (int)compareValue;
		}
		if (value is decimal)
		{
			isValid = (decimal)value < (decimal)compareValue;
		}
		return isValid ? ValidationResult.Success : new ValidationResult(base.ErrorMessage);
	}
}
