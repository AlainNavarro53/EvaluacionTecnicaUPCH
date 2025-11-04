using ClosedXML.Excel;
using Infrastructure.CrossCutting.Constants;
using Infrastructure.CrossCutting.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.CrossCutting.Helpers;

public static class ClosedXmlHelper
{
    public static List<T> ImportExcel<T>(IFormFile? excel, string sheetName)
    {
        var list = new List<T>();
        if (excel is null) return list;

        var workbook = new XLWorkbook(excel.OpenReadStream());
        var worksheet = workbook.Worksheets.FirstOrDefault(s => s.Name == sheetName) ??
                        throw new BadRequestException(MessageConst.TheSheetNameWasNotFoundInTheExcelFile);
        var typeOfObject = typeof(T);
        var properties = typeOfObject.GetProperties();

        var columns = worksheet.FirstRow().Cells()
            .Select((cell, i) => new { ColumnName = cell.GetString(), Index = i + 1 }).ToList();

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            var obj = (T)Activator.CreateInstance(typeOfObject)!;
            foreach (var prop in properties)
            {
                var propertyName = CoreHelper.GetPropertyName(prop);
                var column = columns.FirstOrDefault(col => col.ColumnName.EqualInvariantCulture(propertyName)) ??
                             throw new BadRequestException(MessageConst.ExcelColumnNamesAreNotValid);
                var valueCell = row.Cell(column.Index).GetString().Trim();

                //Validacion es requerido
                var isRequired = CoreHelper.IsRequiredProperty(prop);
                if (isRequired && string.IsNullOrWhiteSpace(valueCell))
                {
                    var message = MessageConst.FieldIsRequired.Replace("{FieldName}", column.ColumnName);
                    throw new BadRequestException(message);
                }

                //Validacion max length
                var attrMaxLength = CoreHelper.GetMaxLengthProperty(prop);
                if (attrMaxLength > 0 && valueCell.Length > attrMaxLength)
                {
                    var message = MessageConst.FieldMaxLength.Replace("{FieldName}", column.ColumnName)
                        .Replace("{MaxLength}", attrMaxLength.ToString());
                    throw new BadRequestException(message);
                }

                var type = prop.PropertyType;

                try
                {
                    prop.SetValue(obj, Convert.ChangeType(valueCell, type));
                }
                catch (Exception)
                {
                    var message = MessageConst.ThevalueEnteredInTheColumnIsInvalid.Replace("{ValueEntered}", valueCell)
                        .Replace("{ColumnName}", column.ColumnName);
                    throw new BadRequestException(message);
                }
            }

            list.Add(obj);
        }

        return list;
    }
}