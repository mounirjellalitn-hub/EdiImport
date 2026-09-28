using EDIImportSOR.Consumer;
using EDIImportSOR.Infrastructure;
using EDIImportSOR.Model.Contexts.EdiImport;
using EDIImportSOR.Model.Contexts.SorAkto;
using EDIImportSOR.Model.Enums;
using EDIImportSOR.Services;
using EDIImportSOR.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using System.Xml;


namespace EDIImportSOR.Service
{
    internal interface IEDIExportSignatureService
    {
        public bool ExportEDIFichiers();
    }
}