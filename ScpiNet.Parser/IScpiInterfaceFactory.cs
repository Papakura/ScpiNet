using System;
using ScpiNet.Parser;

namespace SCPI.Net
{
    /// <summary>
    /// Interface for creating SCPI interface configurations
    /// </summary>
    public interface IScpiInterfaceFactory
    {
        /// <summary>
        /// Creates a SCPI interface with configured callbacks
        /// </summary>
        /// <returns>A configured ScpiInterface structure</returns>
        ScpiStructures.ScpiInterface Create();
    }
}
