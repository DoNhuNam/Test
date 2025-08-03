using MassTransit;
using SharedMessage.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SharedMessage
{
    public static class NameFormatterExtensions
    {
        public static string ToKebabCaseString(this MemberInfo member)
            => KebabCaseEndpointNameFormatter.Instance.SanitizeName(member.Name);
    }
    public class KebabCaseEntityNameFormatter : IEntityNameFormatter
    {
        public string FormatEntityName<T>()
        {
            return StringHelper.GetDescription<T>() + "-" +typeof(T).ToKebabCaseString();
        }
    }

    public static class StringHelper
    {
        public static string GetDescription<T>()
        {
            var type = typeof(T);
            var descriptionAttribute = (DescriptionAttribute)type.GetCustomAttribute(typeof(DescriptionAttribute));
            return descriptionAttribute?.Description ?? string.Empty;
        }
    }
}
