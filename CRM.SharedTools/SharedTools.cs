using System.Text;

namespace CRM;

public static partial class SharedTools
{
    /// <summary>
    /// Converts bytes to a user-friendly file size.
    /// </summary>
    /// <param name="bytes">The byte length value.</param>
    /// <param name="labels">An optional collection of labels to use in place of the defaults.</param>
    /// <returns>A user-friendly file size.</returns>
    public static string BytesToFileSizeLabel(long? bytes, List<string>? labels = null)
    {
        string output = String.Empty;

        if (labels == null || labels.Count() < 4) {
            labels = new List<string> { "b", "kb", "m", "gb" };
        }

        if (bytes > 0) {
            if (bytes < 1024) {
                output = ((int)bytes).ToString() + labels[0];
            } else if (bytes < (1024 * 1024)) {
                output = ((int)(bytes / 1024)).ToString() + labels[1];
            } else if (bytes < (1024 * 1024 * 1024)) {
                output = ((int)(bytes / 1024 / 1024)).ToString() + labels[2];
            } else if (bytes < (1099511627776)) {
                output = ((int)(bytes / 1024 / 1024 / 1024)).ToString() + labels[3];
            }
        }

        return output;
    }

    /// <summary>
    /// Cleans HTML
    /// </summary>
    /// <param name="html">The text that might contain HTML.</param>
    /// <returns>The cleaned HTML.</returns>
    public static string CleanHtml(string? html)
    {
        string output = String.Empty;

        if (!String.IsNullOrWhiteSpace(html)) {
            output = html;

            if (!ContainsHtml(output)) {
                return "<pre class=\"non-html\">" + html + "</pre>";
            }

            int bodyStart = output.ToLower().IndexOf("<body");
            int bodyEnd = output.ToLower().IndexOf("</body");

            if (bodyStart > -1 && bodyEnd > bodyStart) {
                // We have body tags, so just return what is between those tags
                bodyStart = output.IndexOf(">", bodyStart) + 1;
                output = output.Substring(bodyStart, bodyEnd - bodyStart);
            }

            // See if we have any style tags and remove them
            int safety = 0;
            int styleStart = output.ToLower().IndexOf("<style");
            while (styleStart > -1) {
                safety++;
                if (safety > 100) {
                    break;
                }

                int styleEnd = output.ToLower().IndexOf("</style", styleStart);
                if (styleEnd > styleStart) {
                    output = output.Substring(0, styleStart) + output.Substring(styleEnd + 8);
                }
                styleStart = output.ToLower().IndexOf("<style");
            }

            output = output.Replace("</div>", "</div>" + Environment.NewLine);
            output = output.Replace("</p>", "</p>" + Environment.NewLine);

            List<string> validLines = new List<string>();
            var lines = output.Split(Environment.NewLine);
            foreach (var line in lines) {
                if (!String.IsNullOrWhiteSpace(line) && line != "&nbsp;" && line != "<" && line.ToLower() != "<p class=\"msonormal\">&nbsp;</p>") {
                    validLines.Add(line);
                }
            }

            if (validLines.Any()) {
                bool stopped = false;
                StringBuilder updatedOutput = new StringBuilder();

                for (int x = 0; x < validLines.Count(); x++) {
                    var line = validLines[x];
                    var lineLower = line.ToLower();
                    string nextLine = String.Empty;
                    if (x < validLines.Count() - 1) {
                        nextLine = validLines[x + 1];
                    }

                    if (!stopped) {
                        if (lineLower.Contains("<b>from:</b>") || lineLower.Contains("<b>sent:</b>")) {
                            stopped = true;
                        } else if (lineLower.Contains(">on") && lineLower.Contains("wrote:<") && nextLine.ToLower().Contains("{{help-desk-begin-message}}")) {
                            // Exclude lines the start with "<p>on" and end with "wrote:</p>" if the next line is {{help-desk-begin-message}}
                            // Skip this line, as it is the precursor to an included reply and the next line indicates the start of the reply.
                        } else {
                            updatedOutput.AppendLine(line);
                        }
                    }
                }

                output = updatedOutput.ToString();

                output = output.Replace("{{help-desk-begin-message}}", "", StringComparison.InvariantCultureIgnoreCase);

                output = output.Replace("<pre>", "<pre class=\"non-html\">");
            }

            output = FixLinksInHtml(output);
        }

        return output;
    }

    /// <summary>
    /// Indicates if a string contains basic HTML tags.
    /// </summary>
    /// <param name="text">The string to check</param>
    /// <returns>True if the string contains some basic HTML tags.</returns>
    public static bool ContainsHtml(string? text)
    {
        bool output = !String.IsNullOrWhiteSpace(text) && text != System.Web.HttpUtility.HtmlEncode(text);
        return output;
    }

    /// <summary>
    /// Converts a DateOnly? to a DateTime?
    /// </summary>
    /// <param name="dateOnly">The DateOnly? value</param>
    /// <returns>A DateTime? value</returns>
    public static DateTime? DateOnlyToDateTime(DateOnly? dateOnly)
    {
        DateTime? output = null;

        if (dateOnly.HasValue) {
            output = dateOnly.Value.ToDateTime(TimeOnly.Parse("12:00:00 PM"));
        }

        return output;
    }

    /// <summary>
    /// Converts a DateTime? to a DateOnly?
    /// </summary>
    /// <param name="dateTime">The DateTime? value</param>
    /// <returns>A DateOnly? value</returns>
    public static DateOnly? DateTimeToDateOnly(DateTime? dateTime)
    {
        DateOnly? output = null;

        if (dateTime.HasValue) {
            output = DateOnly.FromDateTime(dateTime.Value);
        }

        return output;
    }

    /// <summary>
    /// Converts a string with a DateTime value to a DateOnly?
    /// </summary>
    /// <param name="dateTime">The string with the DateTime value</param>
    /// <returns>A DateOnly? value</returns>
    public static DateOnly? DateTimeToDateOnly(string? dateTime)
    {
        DateOnly? output = null;

        if (!String.IsNullOrWhiteSpace(dateTime)) {
            // See if this is a valid dateTime
            var dt = DateTime.MinValue;

            try {
                dt = Convert.ToDateTime(dateTime);
            } catch { }

            if (dt != DateTime.MinValue) {
                output = DateOnly.FromDateTime(dt);
            }
        }

        return output;
    }

    /// <summary>
    /// Deserializes an object that was serialized as JSON.
    /// </summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="SerializedObject">The serialized object as a JSON string.</param>
    /// <returns>A nullable object of type T.</returns>
    public static T? DeserializeObject<T>(string? SerializedObject)
    {
        var output = default(T);

        if (!String.IsNullOrWhiteSpace(SerializedObject)) {
            try {
                var d = System.Text.Json.JsonSerializer.Deserialize<T>(
                    SerializedObject,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (d != null) {
                    output = d;
                }
            } catch { }
        }

        return output;
    }

    /// <summary>
    /// Sets the 'target="_blank"' attribute on all anchor tags in the HTML.
    /// </summary>
    /// <param name="html">Text that contains HTML.</param>
    /// <returns>The text will all a elements updated to a _blank target.</returns>
    public static string FixLinksInHtml(string? html)
    {
        string output = StringValue(html);

        if (output.Contains("<a")) {
            HtmlAgilityPack.HtmlDocument document = new HtmlAgilityPack.HtmlDocument();
            document.LoadHtml(output);

            var links = document.DocumentNode.SelectNodes("//a");
            if (links != null) {
                foreach (var link in links) {
                    link.SetAttributeValue("target", "_blank");

                    //if (link.Attributes["target"] != null) {
                    //    link.Attributes["target"].Value = "_blank";
                    //} else {
                    //    link.Attributes.Add("target", "blank");
                    //}
                }
            }

            output = document.DocumentNode.OuterHtml;
        }

        return output;
    }

    /// <summary>
    /// Formats a string as a Guid.
    /// </summary>
    /// <param name="input">Formats a string in the Guid format.</param>
    /// <returns>A string formatted in the Guid format.</returns>
    public static string FormatStringAsGuid(string input)
    {
        string output = String.Empty;

        if (!String.IsNullOrEmpty(input)) {
            string guid = input;
            if (guid.Length > 32) {
                guid = input.Substring(0, 32);
            }

            output = guid.Substring(0, 8) + "-" + guid.Substring(8, 4) + "-" + guid.Substring(12, 4) + "-" + guid.Substring(16, 4) + "-" + guid.Substring(20);
        }

        return output;
    }

    /// <summary>
    /// Gets the end of the work day for the given date.
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <param name="workSchedule">The WorkSchedule settings.</param>
    /// <returns>The time as a string.</returns>
    public static string GetWorkDayEnd(DateTime date, DataObjects.WorkSchedule workSchedule)
    {
        string output = String.Empty;

        switch (date.DayOfWeek) {
            case DayOfWeek.Sunday:
                if (workSchedule.Sunday) {
                    output = workSchedule.SundayAllDay ? "11:59:59 pm" : StringValue(workSchedule.SundayEnd);
                }
                break;
            case DayOfWeek.Monday:
                if (workSchedule.Monday) {
                    output = workSchedule.MondayAllDay ? "11:59:59 pm" : StringValue(workSchedule.MondayEnd);
                }
                break;
            case DayOfWeek.Tuesday:
                if (workSchedule.Tuesday) {
                    output = workSchedule.TuesdayAllDay ? "11:59:59 pm" : StringValue(workSchedule.TuesdayEnd);
                }
                break;
            case DayOfWeek.Wednesday:
                if (workSchedule.Wednesday) {
                    output = workSchedule.WednesdayAllDay ? "11:59:59 pm" : StringValue(workSchedule.WednesdayEnd);
                }
                break;
            case DayOfWeek.Thursday:
                if (workSchedule.Thursday) {
                    output = workSchedule.ThursdayAllDay ? "11:59:59 pm" : StringValue(workSchedule.ThursdayEnd);
                }
                break;
            case DayOfWeek.Friday:
                if (workSchedule.Friday) {
                    output = workSchedule.FridayAllDay ? "11:59:59 pm" : StringValue(workSchedule.FridayEnd);
                }
                break;
            case DayOfWeek.Saturday:
                if (workSchedule.Saturday) {
                    output = workSchedule.SaturdayAllDay ? "11:59:59 pm" : StringValue(workSchedule.SaturdayEnd);
                }
                break;
        }

        return output;
    }

    /// <summary>
    /// Gets the start of the work day for the given date.
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <param name="workSchedule">The WorkSchedule settings.</param>
    /// <returns>The time as a string.</returns>
    public static string GetWorkDayStart(DateTime date, DataObjects.WorkSchedule workSchedule)
    {
        string output = String.Empty;

        switch (date.DayOfWeek) {
            case DayOfWeek.Sunday:
                if (workSchedule.Sunday) {
                    output = workSchedule.SundayAllDay ? "12:00:00 am" : StringValue(workSchedule.SundayStart);
                }
                break;
            case DayOfWeek.Monday:
                if (workSchedule.Monday) {
                    output = workSchedule.MondayAllDay ? "12:00:00 am" : StringValue(workSchedule.MondayStart);
                }
                break;
            case DayOfWeek.Tuesday:
                if (workSchedule.Tuesday) {
                    output = workSchedule.TuesdayAllDay ? "12:00:00 am" : StringValue(workSchedule.TuesdayStart);
                }
                break;
            case DayOfWeek.Wednesday:
                if (workSchedule.Wednesday) {
                    output = workSchedule.WednesdayAllDay ? "12:00:00 am" : StringValue(workSchedule.WednesdayStart);
                }
                break;
            case DayOfWeek.Thursday:
                if (workSchedule.Thursday) {
                    output = workSchedule.ThursdayAllDay ? "12:00:00 am" : StringValue(workSchedule.ThursdayStart);
                }
                break;
            case DayOfWeek.Friday:
                if (workSchedule.Friday) {
                    output = workSchedule.FridayAllDay ? "12:00:00 am" : StringValue(workSchedule.FridayStart);
                }
                break;
            case DayOfWeek.Saturday:
                if (workSchedule.Saturday) {
                    output = workSchedule.SaturdayAllDay ? "12:00:00 am" : StringValue(workSchedule.SaturdayStart);
                }
                break;
        }

        return output;
    }

    /// <summary>
    /// Converts a number to a Guid padding with leading zeros.
    /// </summary>
    /// <param name="number">The number to format as a Guid.</param>
    /// <returns>A Guid with all leading zeros and ending in the number provided.</returns>
    public static Guid GuidFromNumber(double number)
    {
        Guid output = Guid.Empty;

        string guid = number.ToString().Replace(".", "").Replace("-", "").Replace("+", "").PadLeft(32, '0');
        try {
            output = new Guid(FormatStringAsGuid(guid));
        } catch { }

        return output;
    }

    /// <summary>
    /// Converts a number to a Guid padding with leading zeros.
    /// </summary>
    /// <param name="number">The number to format as a Guid.</param>
    /// <returns>A Guid with all leading zeros and ending in the number provided.</returns>
    public static Guid GuidFromNumber(int number)
    {
        return GuidFromNumber((double)number);
    }

    /// <summary>
    /// Converts a number to a Guid padding with leading zeros.
    /// </summary>
    /// <param name="number">The number to format as a Guid.</param>
    /// <returns>A Guid with all leading zeros and ending in the number provided.</returns>
    public static Guid GuidFromNumber(long number)
    {
        return GuidFromNumber((double)number);
    }

    /// <summary>
    /// Converts a Guid that is in the number format back to a number.
    /// </summary>
    /// <param name="guid">A Guid that might be in the number format.</param>
    /// <returns>The number or zero.</returns>
    public static int GuidToInt(Guid? guid)
    {
        return GuidToNumber<int>(guid);
    }

    /// <summary>
    /// Converts a Guid that is in the number format back to a number.
    /// </summary>
    /// <typeparam name="T">The type of object to return.</typeparam>
    /// <param name="guid">A Guid that might be in the number format.</param>
    /// <returns>The number or zero as type T.</returns>
    public static T? GuidToNumber<T>(Guid? guid)
    {
        T? output = default(T);

        if (guid.HasValue) {
            var g = guid.Value.ToString().Replace("-", "");
            if (!String.IsNullOrWhiteSpace(g)) {
                try {
                    if (typeof(T) == typeof(int)) {
                        output = (T)(object)(Convert.ToInt32(g));
                    } else if (typeof(T) == typeof(long)) {
                        long l = 0;
                        long.TryParse(g, out l);
                        output = (T)(object)(l);
                    } else if (typeof(T) == typeof(uint)) {
                        uint u = 0;
                        uint.TryParse(g, out u);
                        output = (T)(object)(u);
                    } else if (typeof(T) == typeof(ulong)) {
                        ulong ul = 0;
                        ulong.TryParse(g, out ul);
                        output = (T)(object)(ul);
                    } else if (typeof(T) == typeof(System.Numerics.BigInteger)) {
                        System.Numerics.BigInteger bi = 0;
                        System.Numerics.BigInteger.TryParse(g, out bi);
                        output = (T)(object)(bi);
                    }

                } catch { }
            }
        }

        if (output == null) {
            output = (T)(object)(0);
        }

        return output;
    }

    /// <summary>
    /// Gets the Guid value or Guid.Empty if there is no value.
    /// </summary>
    /// <param name="value">A nullable Guid value.</param>
    /// <returns>The Guid value or Guid.Empty if there is no value.</returns>
    public static Guid GuidValue(Guid? value)
    {
        var output = value.HasValue ? value.Value : Guid.Empty;
        return output;
    }

    /// <summary>
    /// Gets the Guid value from a string that might contain a Guid.
    /// </summary>
    /// <param name="value">A string that might be a Guid value.</param>
    /// <returns>The Guid value or Guid.Empty if there was no value.</returns>
    public static Guid GuidValue(string? value)
    {
        Guid output = Guid.Empty;

        if (!String.IsNullOrWhiteSpace(value)) {
            try {
                output = new Guid(value);
            } catch { }
        }

        return output;
    }

    /// <summary>
    /// Indicates if the given date is a workday.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="workSchedule">The WorkSchedule object.</param>
    /// <returns>True if the given date is a workday.</returns>
    public static bool IsWorkday(DateTime date, DataObjects.WorkSchedule workSchedule)
    {
        bool output = false;

        switch (date.DayOfWeek) {
            case DayOfWeek.Sunday:
                output = workSchedule.Sunday;
                break;
            case DayOfWeek.Monday:
                output = workSchedule.Monday;
                break;
            case DayOfWeek.Tuesday:
                output = workSchedule.Tuesday;
                break;
            case DayOfWeek.Wednesday:
                output = workSchedule.Wednesday;
                break;
            case DayOfWeek.Thursday:
                output = workSchedule.Thursday;
                break;
            case DayOfWeek.Friday:
                output = workSchedule.Friday;
                break;
            case DayOfWeek.Saturday:
                output = workSchedule.Saturday;
                break;
        }

        return output;
    }

    /// <summary>
    /// Converts a List of strings to a CSV string.
    /// </summary>
    /// <param name="items">A List of strings.</param>
    /// <returns>The list formatted as CSV.</returns>
    public static string ListOfStringsToCsv(List<string>? items)
    {
        string output = String.Empty;

        if (items != null && items.Any()) {
            foreach (var item in items) {
                if (!String.IsNullOrWhiteSpace(item)) {
                    if (output != String.Empty) {
                        output += ", ";
                    }
                    output += item.Trim();
                }
            }
        }

        return output;
    }

    /// <summary>
    /// Trims a string to a maximum length.
    /// </summary>
    /// <param name="input">The string to trim.</param>
    /// <param name="maxLength">The maximum length for the string.</param>
    /// <param name="addEllipses">Option to add ellipses to trimmed strings to indicate they were trimmed.</param>
    /// <returns>The original string if it's under the max length, or a trimmed string to the maximum length.</returns>
    public static string MaxStringLength(string? input, int maxLength = 100, bool addEllipses = false)
    {
        string output = String.Empty;

        if (!String.IsNullOrWhiteSpace(input)) {
            output = input;

            if (output.Length > maxLength) {
                output = output.Substring(0, maxLength);
                if (addEllipses) {
                    output += "...";
                }
            }
        }

        return output;
    }

    /// <summary>
    /// Returns only the numbers found in a given string.
    /// </summary>
    /// <param name="input">The string to parse.</param>
    /// <returns>A string with only numbers from the given string.</returns>
    public static string NumbersOnly(string? input)
    {
        string output = String.Empty;

        if (!String.IsNullOrWhiteSpace(input)) {
            foreach (char c in input) {
                switch (c) {
                    case '0':
                    case '1':
                    case '2':
                    case '3':
                    case '4':
                    case '5':
                    case '6':
                    case '7':
                    case '8':
                    case '9':
                        output += c.ToString();
                        break;
                }
            }
        }

        return output;
    }

    /// <summary>
    /// Calculates the percentage of a count compared to a total.
    /// </summary>
    /// <param name="count">The current count.</param>
    /// <param name="total">The total items.</param>
    /// <returns>A decimal with the percentage.</returns>
    public static decimal Percentage(int count, int total)
    {
        decimal output = 0;

        if (count > 0 && total > 0) {
            output = (decimal)((decimal)count / (decimal)total * 100);
        }

        return output;
    }

    /// <summary>
    /// Recurses an exception and any inner exceptions.
    /// </summary>
    /// <param name="ex">The exception.</param>
    /// <param name="ShowExceptionType">Option to include the exception type in the results.</param>
    /// <returns>A list of strings containing any exceptions.</returns>
    public static List<string> RecurseException(Exception ex, bool ShowExceptionType = true)
    {
        List<string> output = new List<string>();

        if (ex != null) {
            if (!String.IsNullOrWhiteSpace(ex.Message)) {
                if (ShowExceptionType) {
                    output.Add(ex.GetType().ToString() + ": " + ex.Message);
                } else {
                    output.Add(ex.Message);
                }

            }

            if (ex.InnerException != null) {
                var inner = RecurseException(ex.InnerException, ShowExceptionType);
                if (inner.Any()) {
                    foreach (var message in inner) {
                        output.Add(message);
                    }
                }
            }
        }

        return output;
    }

    public static string RecurseExceptionAsString(Exception ex, bool ShowExceptionType = true)
    {
        string output = String.Empty;

        var exceptions = RecurseException(ex, ShowExceptionType);

        if (exceptions.Any()) {
            output = String.Join(" | ", exceptions);
        }

        return output;
    }

    /// <summary>
    /// Gets the value of a nullable string.
    /// </summary>
    /// <param name="input">A nullable string.</param>
    /// <returns>The original string or an empty string if the input was null.</returns>
    public static string StringValue(string? input)
    {
        return !String.IsNullOrWhiteSpace(input) ? input : String.Empty;
    }

    /// <summary>
    /// Serializes an object to JSON using the System.Text.Json.JsonSerializer.
    /// </summary>
    /// <param name="Object">The object to serialize.</param>
    /// <param name="formatOutput">Option to format the output with indenting.</param>
    /// <returns>The JSON of the object.</returns>
    public static string SerializeObject(object? Object, bool formatOutput = false)
    {
        string output = String.Empty;

        if (Object != null) {
            if (formatOutput) {
                output += System.Text.Json.JsonSerializer.Serialize(Object, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            } else {
                output += System.Text.Json.JsonSerializer.Serialize(Object);
            }
        }

        return output;
    }

    /// <summary>
    /// URL decodes the given input.
    /// </summary>
    /// <param name="url">The input to be decoded.</param>
    /// <returns>The UrlDecoded text.</returns>
    public static string UrlDecode(string? url)
    {
        string output = String.Empty;

        if (!String.IsNullOrWhiteSpace(url)) {
            output = System.Web.HttpUtility.UrlDecode(url);
        }

        return output;
    }

    /// <summary>
    /// URL encodes the given input.
    /// </summary>
    /// <param name="url">The input to be encoded.</param>
    /// <returns>The UrlEncoded text.</returns>
    public static string UrlEncode(string? url)
    {
        string output = String.Empty;

        if (!String.IsNullOrWhiteSpace(url)) {
            output = System.Web.HttpUtility.UrlEncode(url);
        }

        return output;
    }
}