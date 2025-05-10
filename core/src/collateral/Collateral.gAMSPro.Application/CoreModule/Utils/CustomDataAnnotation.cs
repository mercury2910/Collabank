using Collateral.gAMSPro.Consts;
using Core.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Utils
{
    public class ValidStringAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var str = value as string;
            if (str == null)
            {
                return new ValidationResult("Value must be a string.");
            }

            if (str.StartsWith(" ") || str.EndsWith(" ") || str.Contains("  "))
            {
                return new ValidationResult("The string should not start or end with a space or contain consecutive spaces.");
            }

            return ValidationResult.Success;
        }
    }

    public class ValidRecordStatusAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var recordStatus = value as string;
            var constants = typeof(RecordStatusConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (recordStatus == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class ValidStatusRackAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var statusRack = value as string;
            var constants = typeof(StatusRackConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (statusRack == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class ActiveStatusAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var recordStatus = value as string;
            return recordStatus == RecordStatusConsts.Active;
        }
    }

    public class NotApproveStatusAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var approveStatus = value as string;
            return approveStatus == ApproveStatusConsts.NotApprove;
        }
    }

    public class ValidApproveStatusAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var approveStatus = value as string;
            var constants = typeof(ApproveStatusConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (approveStatus == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class ValidResultTypeAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var resultType = value as string;
            var constants = typeof(ResultTypeConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (resultType == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class ValidExecAreaAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var execArea = value as string;
            var constants = typeof(ExecAreaConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (execArea == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }


    public class ValidPostProcessAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var postProcess = value as string;
            var constants = typeof(PostProcessConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (postProcess == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class ValidActionResultAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var actionResult = value as string;
            var constants = typeof(ActionResultConsts).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            foreach (var constant in constants)
            {
                if (actionResult == constant.GetValue(null) as string)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var currentValue = value as DateTime?;
            var comparisonValue = validationContext.ObjectType.GetProperty(_comparisonProperty).GetValue(validationContext.ObjectInstance) as DateTime?;

            if (currentValue == null || comparisonValue == null)
            {
                return ValidationResult.Success;
            }

            if (currentValue <= comparisonValue)
            {
                return new ValidationResult(ErrorMessage = "RequiredCompletionTime must be greater than ExecTime");
            }

            return ValidationResult.Success;
        }
    }

    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            DateTime dateTime;
            var isValid = DateTime.TryParse(Convert.ToString(value), out dateTime);
            return (isValid && dateTime >= DateTime.Now);
        }

        public override string FormatErrorMessage(string name)
        {
            return "The field " + name + " must be a date in the future.";
        }
    }
}
