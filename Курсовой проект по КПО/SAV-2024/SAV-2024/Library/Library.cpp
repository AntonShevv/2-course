#include <iostream>

using namespace std;

extern "C"
{
    char* getcurrentdate() {
        time_t now = time(0);

        struct tm t;
        #ifdef _WIN32 
        localtime_s(&t, &now);
        #else
        localtime_r(&now, &t);
        #endif

        static char date[11];
        date[0] = '0' + (t.tm_year + 1900) / 1000 % 10;
        date[1] = '0' + (t.tm_year + 1900) / 100 % 10;
        date[2] = '0' + (t.tm_year + 1900) / 10 % 10;
        date[3] = '0' + (t.tm_year + 1900) % 10;
        date[4] = '-';
        date[5] = '0' + (t.tm_mon + 1) / 10;
        date[6] = '0' + (t.tm_mon + 1) % 10;
        date[7] = '-';
        date[8] = '0' + t.tm_mday / 10; 
        date[9] = '0' + t.tm_mday % 10;
        date[10] = '\0';

        return date;
    }


    int lexcompare(const char* s1, const char* s2) {
        size_t len1 = strlen(s1);
        size_t len2 = strlen(s2);

        if (len1 != len2) return -1;

        for (size_t i = 0; i < len1; ++i) {
            if (s1[i] != s2[i]) return -1;
        }

        return 1;
    }


    void ConsoleInt(int a) {
        std::cout << a << std::endl;
    }

    void ConsoleStr(const char* ptr1) {  

        if (ptr1 == nullptr) {
            std::cout << std::endl;
            return;
        }
        std::cout << ptr1 << std::endl; 
    }

    void ConsolePause() {
        std::cout << "\n";
        system("pause");
    }

}
