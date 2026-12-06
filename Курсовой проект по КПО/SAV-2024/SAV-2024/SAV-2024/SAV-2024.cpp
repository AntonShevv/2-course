#include "stdafx.h"

int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_ALL, "Rus");
    Log::LOG log = Log::INITLOG;
    try
    {
        Parm::PARM parm = Parm::getparm(argc, argv);
        log = Log::getlog(parm.log);

        Log::WriteLog(log);
        Log::WriteParm(log, parm);
        In::IN in = In::getin(parm.in);
        Log:WriteIn(log, in);
        LA::Tables Tables = LA::Lex_analyz(in);

        LA::Inf inf;
        cout << inf.iddatatype;
        LT::PrintTable(Tables.LexTable, "Lexems.txt");
        MFST_TRACE_START                                    // отладка
            MFST::Mfst mfst(Tables, GRB::getGreibach());    // автомат
        mfst.start();                                       // старт синтаксического анализа
        mfst.savededucation();                              //  сохранить вывести правило вывода
        mfst.printrules();                                  // вывывести правило вывода
    

        std::vector<SA::Function> functions = SA::SemAnalysis(Tables);
        GEN::Generation(parm.out, Tables, functions);
        IT::PrintTable(Tables.idTable);
        LT::PrintTable(Tables.LexTable,"UpdatedLexems.txt");
        Log::Close(log);
    }
    catch (Error::ERROR e)
    {
        Log::WriteError(log, e);
        cout << "Ошибка " << e.id << ": " << e.message << ", строка " << e.inext.line << ",позиция " << e.inext.col << std::endl;
    }
    system("pause");
    return 0;
}
