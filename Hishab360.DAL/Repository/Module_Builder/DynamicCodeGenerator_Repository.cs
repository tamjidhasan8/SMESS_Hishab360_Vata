/* Automatic Code Generator by Istiak AI */
using Hishab360.DAL.Interface.Module_Builder;
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System.Reflection;
using Hishab360.DTO.Entity.Module_Builder;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.AspNetCore.Mvc.Razor;
using System.Text;
using Newtonsoft.Json;

namespace Hishab360.DAL.Repository.Module_Builder
{
    public class DynamicCodeGenerator_Repository : IDynamicCodeGenerator_Repository
    {
        private readonly ApplicationPartManager _partManager;
        private readonly IRazorViewEngine _razorViewEngine;

        public DynamicCodeGenerator_Repository(ApplicationPartManager partManager, IRazorViewEngine razorViewEngine)
        {
            _partManager = partManager;
            _razorViewEngine = razorViewEngine;
        }
        public void GenerateAndSaveDynamicModel(string tableName, List<TableDesign_Entity> tableDesign)
        {
            string code = GetModelClassCode(tableName, tableDesign);
            string outputPath = Path.Combine("E:\\Personal\\Work\\Manufacturing Business Management\\Hishab360.DTO\\", "Entity");
            string modelFilePath = Path.Combine(outputPath, tableName + "_Entity.cs");
            File.WriteAllText(modelFilePath, code);

            //Add this model to DBContext
            AddModelToDBContext(tableName);
        }
        public void GenerateAndSaveDynamicController(string tableName, List<TableDesign_Entity> tableDesign)
        {
            string controllerCode = GetControllerClassCode(tableName, tableDesign);
            string controllerFilePath = Path.Combine("E:\\Personal\\Work\\Manufacturing Business Management\\Hishab360\\", "Controllers", tableName + "Controller.cs");
            File.WriteAllText(controllerFilePath, controllerCode);

            //Creating folder for view
            string newFolderPath = Path.Combine("E:\\Personal\\Work\\Manufacturing Business Management\\Hishab360\\Views\\", tableName);
            Directory.CreateDirectory(newFolderPath);
        }
        public void GenerateAndSaveDynamicView(string tableName, List<TableDesign_Entity> tableDesign)
        {
            string fileName = string.Empty;
            string viewSource = string.Empty;
            for (int i = 1; i <= 3; i++)
            {
                if (i == 1)
                {
                    fileName = "Index";
                    viewSource = GetIndexPageViewCode(tableName, tableDesign);
                } 
                else if (i == 2)
                {
                    fileName = "Create";
                    viewSource= GetCreatePageViewCode(tableName, tableDesign);
                }
                else if (i == 3)
                {
                    fileName = "Edit";
                    viewSource= GetEditPageViewCode(tableName, tableDesign);
                }
                string viewFilePath = Path.Combine("E:\\Personal\\Work\\Manufacturing Business Management\\Hishab360\\Views\\" + tableName, fileName+".cshtml");
                System.IO.File.WriteAllText(viewFilePath, viewSource, Encoding.UTF8);
            }
        }
        private void AddModelToDBContext(string tableName)
        {
            string existingFilePath = "E:\\Personal\\Work\\Manufacturing Business Management\\Hishab360\\Data\\ApplicationDbContext.cs";
            string propertyName = tableName+" "; // DbSet property name
            string propertyType = " DbSet<"+ tableName + "_Entity> "; // DbSet property type

            string code = File.ReadAllText(existingFilePath);

            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(code);
            CompilationUnitSyntax root = syntaxTree.GetCompilationUnitRoot();

            ClassDeclarationSyntax classDeclaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();
            if (classDeclaration != null)
            {
                PropertyDeclarationSyntax propertyDeclaration = SyntaxFactory.PropertyDeclaration(
                    SyntaxFactory.ParseTypeName(propertyType),
                    SyntaxFactory.Identifier(propertyName)
                )
                .WithModifiers(SyntaxTokenList.Create(SyntaxFactory.Token(SyntaxKind.PublicKeyword)))
                .WithAccessorList(
                    SyntaxFactory.AccessorList(
                        SyntaxFactory.List(new[]
                        {
                            SyntaxFactory.AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken)),
                            SyntaxFactory.AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
                        })
                    )
                );

                ClassDeclarationSyntax newClassDeclaration = classDeclaration.AddMembers(propertyDeclaration);
                root = root.ReplaceNode(classDeclaration, newClassDeclaration);

                code = root.NormalizeWhitespace().ToFullString();
                File.WriteAllText(existingFilePath, code);
            }
        }
        private string GetModelClassCode(string tableName, List<TableDesign_Entity> tableDesign)
        {
            var props = string.Empty;
            foreach (var column in tableDesign)
            {
                if (column.InputType== "ForeignKey")
                {
                    string foreignTableName = GetForeignTable(column.Remark); 
                    props += @Environment.NewLine + "\t\t public " + column.ModelType + "? " + column.ColumnName + " { get; set; }";
                    props += @Environment.NewLine + @""+"\t\t"+@"[ForeignKey(""" + column.ColumnName + @""")]";
                    props += @Environment.NewLine + "\t\t public " + foreignTableName + "_Entity " + foreignTableName + " { get; set; }";
                }
                else
                {
                    props += @Environment.NewLine + "\t\t public " + column.ModelType + " " + column.ColumnName + " { get; set; }";
                }
            }
            string contain = @"/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class " + tableName + "_Entity" + @"
    {" + props + @"
    }
}
";
            return contain;
        }
        private string GetControllerClassCode(string tableName, List<TableDesign_Entity> tableDesign)
        {
            string includeModels = string.Empty;
            string viewData = string.Empty;
            foreach (var column in tableDesign)
            {
                if (column.InputType == "ForeignKey")
                {
                    string foreignTableName = GetForeignTable(column.Remark);
                    string selectList= GetSelectListForDropdown(column.Remark);
                    includeModels += @Environment.NewLine + "\t\t\t\t.Include(t => t." + foreignTableName + ")";
                    viewData += @Environment.NewLine + selectList;
                }
            }
            string contain = @"/* Automatic Genareted Controller by Istiak AI */
using System.Linq;
using System.Threading.Tasks;
using Hishab360.DAL.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;

namespace Hishab360.Web.Controllers
{
    public class " + tableName+ @"Controller : Controller
    {
        private readonly ApplicationDbContext _context;
        public " + tableName + @"Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context." + tableName + includeModels + @".ToListAsync());
        }

        public IActionResult Create()
        {"+viewData+@"
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(" + tableName + "_Entity " + tableName + @")
        {
            if (ModelState.IsValid)
            {" + viewData + @"
                _context.Add(" + tableName + @");
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(" + tableName + @");
        }

        public async Task<IActionResult> Edit(int? id)
        {" + viewData + @"
            if (id == null)
            {
                return NotFound();
            }

            var " + tableName + @" = await _context." + tableName + @".FindAsync(id);
            if (" + tableName + @" == null)
            {
                return NotFound();
            }
            return View(" + tableName + @");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, " + tableName + "_Entity " + tableName + @")
        {
                if (id != " + tableName + @".id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(" + tableName + @");
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!" + tableName + "Exists(" + tableName + @".id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(" + tableName + @");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var " + tableName + " = await _context." + tableName + @".FindAsync(id);
            _context." + tableName + ".Remove(" + tableName + @");
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool " + tableName + @"Exists(int id)
        {
            return _context." + tableName + @".Any(e => e.id == id);
        }
    }
}
";
            return contain;
        }
        private string GetIndexPageViewCode(string tableName, List<TableDesign_Entity> tableDesign)
        {
            var caption = string.Empty;
            var data = string.Empty;
            foreach (var column in tableDesign)
            {
                caption += @Environment.NewLine + @"<th class=""sorting_asc"" tabindex=""0"" aria-controls=""example1"" rowspan=""1"" colspan=""1"" aria-sort=""ascending"" aria-label=""Rendering engine: activate to sort column descending"">"+column.Caption+"</th>";
            }
            foreach (var column1 in tableDesign)
            {
                if (column1.InputType== "ForeignKey")
                {
                    string foreignTableName = GetForeignTable(column1.Remark);
                    string foreignTableValue = GetForeignTableValue(column1.Remark);
                    data += @Environment.NewLine + @"<td>@item." + foreignTableName + @"." + foreignTableValue + @"</td>";
                }
                else
                {
                    data += @Environment.NewLine + @"<td>@Html.DisplayFor(modelItem => item." + column1.ColumnName + ")</td>";
                }
            }
            string contain = $@"@*Automatic Genareted View by Istiak AI*@
@model IEnumerable<Hishab360.DTO.Entity." + tableName + @"_Entity>
@{
    ViewData[""Title""] = ""Index"";
    Layout = ""~/Views/Shared/_MainLayout.cshtml"";
    <link rel=""stylesheet"" type=""text / css"" herf=""https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.5.2/css/bootstrap.css"" />
    <link rel = ""stylesheet"" type = ""text/css"" herf = ""https://cdn.datatables.net/1.10.24/css/dataTables.bootstrap4.min.css"" />

    <style>
     
        .FilterStuff > div {
        float: none;
        }
        .dataTables_wrapper.FilterStuff.dataTables_filter {
            float: right
        }
    </style>
}
<div style=""text-align:center"" >
    <br />
    <h2 style=""color:mediumblue"" ><b>" + tableName + @" List</b></h2>
    <hr style=""width:200px;height:10px;"" />
</div>
<div class=""row"" >
    <div class=""col-md-12"" >
        <div class=""card"" >
            <div class=""card-header"" >
                <a class=""btn btn-success"" asp-action=""Create"" ><i class=""fa fa-plus"" ></i>Add " + tableName + @"</a>
                <p id=""saveSuccess"" class=""float-right"" style =""display:block; color:green"" ></p>
                <p id=""editSuccess"" class=""float-right"" style=""display:block; color:mediumblue"" ></p>
                <p id=""deleteSuccess"" class=""float-right"" style =""display:block; color:red"" ></p>
            </div>
            <!-- /.card-header -->
            <div class=""card-body"" >
                <div id=""example1_wrapper"" class=""dataTables_wrapper dt-bootstrap4"" >
                    <div class=""col-sm-12"" >
                        <table id=""mytable"" class=""table table-bordered table-striped dataTable dtr-inline"" role=""grid"" aria-describedby=""example1_info"" >
                            <thead>
                                <tr role=""row"" >" + caption+ @"
<th class=""sorting_asc"" tabindex=""0"" aria-controls=""example1"" rowspan=""1"" colspan=""1"" aria-sort=""ascending"" aria-label=""Rendering engine: activate to sort column descending"">Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach (var item in Model)
                                {
                                    <tr>" + data + @"
<td>
    <a asp-action=""Edit"" asp-route-id=""@item.id""><i class=""fa fa-edit"" aria-hidden=""true""></i></a> |
    <a asp-action=""Delete"" asp-route-id=""@item.id""><i class=""fa fa-trash"" aria-hidden=""true""></i></a>
</td>
                                    </tr>
                                }
                            </tbody>

                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</ div >
@section scripts{
    <script src=""https://code.jquery.com/jquery-3.5.1.js""></script>
    <script src=""https://cdn.datatables.net/1.10.24/js/jquery.dataTables.min.js""></script>
    <script src=""https://cdn.datatables.net/1.10.24/js/dataTables.bootstrap4.min.js""></script>

    <script>
        $(document).ready(function () {
            $('#mytable').DataTable({
                language: { search: '', searchPlaceholder: ""Search..."" },
                dom: '<""ButtonStuff""B><""FilterStuff""f>t<""bottom""p><""Bfrtip"">'
            });
        });
    </script>
}
";
            return contain;
        }
        private string GetCreatePageViewCode(string tableName, List<TableDesign_Entity> tableDesign)
        {
            var inputBoxs = string.Empty;
            foreach (var column in tableDesign)
            {
                if (column.InputType != "PrimaryKey")
                {
                    if (column.InputType == "ForeignKey")
                    {
                        string foreignTableName = GetForeignTable(column.Remark);
                        inputBoxs += @Environment.NewLine + @"<div class=""form-group"">
	<label class=""control-label"">" + column.Caption + @"</label>
    <select asp-for=""" + column.ColumnName + @""" asp-items=""ViewBag."+ foreignTableName.ToLower()+ @"""  class=""form-control""></select>
	<span asp-validation-for=""" + column.ColumnName + @""" class=""text-danger""></span>
</div>";
                    }
                    else
                    {
                        inputBoxs += @Environment.NewLine + @"<div class=""form-group"">
	<label class=""control-label"">" + column.Caption + @"</label>
    <input type=""" + column.InputType + @""" asp-for=""" + column.ColumnName + @""" class=""form-control"" />
	<span asp-validation-for=""" + column.ColumnName + @""" class=""text-danger""></span>
</div>";
                    }
                }
            }

            string contain = $@"@*Automatic Genareted View by Istiak AI*@
@model Hishab360.DTO.Entity." + tableName + @"_Entity
@{
    ViewData[""Title""] = ""Create"";
    Layout = ""~/Views/Shared/_MainLayout.cshtml"";
}
<br />
<div class=""row"">
    <div class=""col-md-2""></div>
    <div class=""col-md-8"">
        <div class=""card"">
            <div class=""card-header"">
                <p> <h4 style=""text-align:center;color:blue""><b>Create " + tableName + @"</b></h4></p>
            </div>
            <div class=""card-body"">
                <form asp-action=""Create"">
                    <div asp-validation-summary=""ModelOnly"" class=""text-danger""></div>
" + inputBoxs + @"
                    <div class=""form-group"">
                        <input type=""submit"" value=""Create"" class=""btn btn-primary float-right""/>
                        <p class=""float-right"">&nbsp;</p>
                        <a class=""btn btn-info float-right"" asp-action=""Index"">Back</a>
                    </div>
                </form>
            </div>
        </div>
        </div>
    <div class=""col-md-2""></div>
</div>

<div>  
</div>
";
            return contain;
        }
        private string GetEditPageViewCode(string tableName, List<TableDesign_Entity> tableDesign)
        {
            var inputBoxs = string.Empty;
            foreach (var column in tableDesign)
            {
                if (column.InputType != "PrimaryKey")
                {
                    if (column.InputType == "ForeignKey")
                    {
                        string foreignTableName = GetForeignTable(column.Remark);
                        inputBoxs += @Environment.NewLine + @"<div class=""form-group"">
	<label class=""control-label"">" + column.Caption + @"</label>
    <select asp-for=""" + column.ColumnName + @""" asp-items=""ViewBag." + foreignTableName.ToLower() + @"""  class=""form-control""></select>
	<span asp-validation-for=""" + column.ColumnName + @""" class=""text-danger""></span>
</div>";
                    }
                    else
                    {
                        inputBoxs += @Environment.NewLine + @"<div class=""form-group"">
	<label class=""control-label"">" + column.Caption + @"</label>
    <input type=""" + column.InputType + @""" asp-for=""" + column.ColumnName + @""" class=""form-control"" />
	<span asp-validation-for=""" + column.ColumnName + @""" class=""text-danger""></span>
</div>";
                    }
                }
            }
            string contain = $@"@*Automatic Genareted View by Istiak AI*@
@model Hishab360.DTO.Entity." + tableName + @"_Entity
@{
    ViewData[""Title""] = ""Edit"";
    Layout = ""~/Views/Shared/_MainLayout.cshtml"";
}
<br />
<div class=""row"">
    <div class=""col-md-2""></div>
    <div class=""col-md-8"">
        <div class=""card"">
            <div class=""card-header"">
                <p> <h4 style=""text-align:center;color:blue""><b>Create Product</b></h4></p>
            </div>
            <div class=""card-body"">
                <form asp-action=""Edit"">
                    <div asp-validation-summary=""ModelOnly"" class=""text-danger""></div>
                    <input type=""hidden"" asp-for=""id"" />
" + inputBoxs + @"
                    <div class=""form-group"">
                        <input type=""submit"" value=""Create"" class=""btn btn-primary float-right""/>
                        <p class=""float-right"">&nbsp;</p>
                        <a class=""btn btn-info float-right"" asp-action=""Index"">Back</a>
                    </div>
                </form>
            </div>
        </div>
    </div>
    <div class=""col-md-2""></div>
</div>

<div>
    <a asp-action=""Index"">Back to List</a>
</div>
";
            return contain;
        }
        private string GetForeignTable(string remark)
        {
            string myString = remark;
            dynamic jsonObject = JsonConvert.DeserializeObject(myString);
            string foreignTable = jsonObject.RelationTable;
            return foreignTable;
        }
        private string GetForeignTableValue(string remark)
        {
            string myString = remark;
            dynamic jsonObject = JsonConvert.DeserializeObject(myString);
            string foreignTableValue = jsonObject.Value;
            return foreignTableValue;
        }
        private string GetSelectListForDropdown(string remark)
        {
            string viewData = string.Empty;
            string myString = remark;
            dynamic jsonObject = JsonConvert.DeserializeObject(myString);
            string relationTable = jsonObject.RelationTable;
            string key = jsonObject.Key;
            string value = jsonObject.Value;
            viewData = @""+"\t\t\t"+@"ViewData[""" + relationTable.ToLower()+ @"""] = new SelectList(_context." + relationTable + @".ToList(), """ + key + @""", """ + value + @""");";
            return viewData;
        }
    }
}
