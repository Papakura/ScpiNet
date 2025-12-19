#pragma once

#ifdef SCPIPARSER_EXPORTS
#define SCPIPARSER_API __declspec(dllexport)
#else
#define SCPIPARSER_API __declspec(dllimport)
#endif

extern "C" {
    // Example function - replace with your actual SCPI parser functions
    SCPIPARSER_API int ParseScpiCommand(const char* command);
    
    // Debug function to get the size of scpi_t structure
    SCPIPARSER_API int GetScpiContextSize();
}
