#include "FST.h" 
#include <tchar.h>
#include <iostream>
#include <cwchar>

int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_CTYPE, "Russian");
    FST::FST fst1(
        "rps;e",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(4, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5), FST::RELATION(';', 9)),//7
        FST::NODE(3, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst1))
        std::cout << "Цепочка " << fst1.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst1.string << " не распознана\n";
    FST::FST fst2(
        "rsps;se",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst2))
        std::cout << "Цепочка " << fst2.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst2.string << " не распознана\n";
    FST::FST fst3(
        "rsc;s;c;s;sse",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst3))
        std::cout << "Цепочка " << fst3.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst3.string << " не распознана\n";
    FST::FST fst4(
        "rc;s;se",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst4))
        std::cout << "Цепочка " << fst4.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst4.string << " не распознана\n";
    FST::FST fst5(
        "rspss;se",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst5))
        std::cout << "Цепочка " << fst5.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst5.string << " не распознана\n";
    FST::FST fst6(
        "rssdps;pss",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst6))
        std::cout << "Цепочка " << fst6.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst6.string << " не распознана\n";
    FST::FST fst7(
        "rsc;s;s",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst7))
        std::cout << "Цепочка " << fst7.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst7.string << " не распознана\n";
    FST::FST fst8(
        "rssssssasdf",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst8))
        std::cout << "Цепочка " << fst8.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst8.string << " не распознана\n";
    FST::FST fst9(
        "rsppesr",
        11,
        FST::NODE(2, FST::RELATION('r', 1), FST::RELATION('r', 2)),//0
        FST::NODE(3, FST::RELATION('s', 1), FST::RELATION('s', 2), FST::RELATION('s', 5)),//1
        FST::NODE(1, FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 4)),//3
        FST::NODE(3, FST::RELATION('s', 4), FST::RELATION('s', 5), FST::RELATION('s', 7)), //4
        FST::NODE(1, FST::RELATION('p', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION('s', 7)),//6
        FST::NODE(3, FST::RELATION(';', 8), FST::RELATION(';', 2), FST::RELATION(';', 5)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('s', 9)),//8
        FST::NODE(1, FST::RELATION('e', 10)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst9))
        std::cout << "Цепочка " << fst9.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst9.string << " не распознана\n";

    FST::FST fst20(
        "rspsss;c;s;psss;ssse",
        10,
        FST::NODE(1, FST::RELATION('r', 1)),//0
        FST::NODE(3, FST::RELATION('s', 2), FST::RELATION('p', 4), FST::RELATION('c', 3)),//1
        FST::NODE(3, FST::RELATION('s', 2), FST::RELATION('p', 4), FST::RELATION('c', 3)),//2
        FST::NODE(1, FST::RELATION(';', 5)),//3
        FST::NODE(1, FST::RELATION('s', 6)), //4
        FST::NODE(1, FST::RELATION('s', 6)), //5
        FST::NODE(2, FST::RELATION('s', 6), FST::RELATION(';', 7)),//6
        FST::NODE(4, FST::RELATION('p', 4), FST::RELATION('c', 3), FST::RELATION('s', 8), FST::RELATION('e', 9)),//7
        FST::NODE(2, FST::RELATION('s', 8), FST::RELATION('e', 9)),//8
        FST::NODE(1, FST::RELATION('e', 9)),//9
        FST::NODE()//10
    );
    if (FST::execute(fst20))
        std::cout << "Цепочка " << fst20.string << " распознана\n";
    else
        std::cout << "Цепочка " << fst20.string << " не распознана\n";
    return 0;
}
