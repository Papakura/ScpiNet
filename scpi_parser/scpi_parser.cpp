#include "scpi_parser.h"
#include "inc/scpi/scpi.h"

extern "C" {
    SCPIPARSER_API int ParseScpiCommand(const char* command) {
        // TODO: Implement SCPI command parsing
        if (command == nullptr) {
            return -1;
        }
        return 0;
    }
    
    SCPIPARSER_API int GetScpiContextSize() {
        return sizeof(scpi_t);
    }
}
