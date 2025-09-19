using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de RegistrarPersonaResponse
/// </summary>
[DataContract]
public class RegistrarPersonaResponse:ResponseDTO
{
    public RegistrarPersonaResponse()
    {    }

    [DataMember]
    public int IdPersona { get; set; }
}