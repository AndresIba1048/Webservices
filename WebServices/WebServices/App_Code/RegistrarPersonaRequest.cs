using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de RegistrarPersonaRequest
/// </summary>
[DataContract]
public class RegistrarPersonaRequest:RequestDTO
{
    public RegistrarPersonaRequest()
    { }
    [DataMember]
    public string Nombre { get; set; }
    [DataMember]
    public string Apellido { get; set; }
    [DataMember]
    public string Descripcion { get; set; }
}