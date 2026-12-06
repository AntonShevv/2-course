#include "stdafx.h"
namespace Fib
{
    unsigned long long Fibonachi(unsigned long long n)
    {
		if (n == 0)
		{
			return 0;
		}	
		if (n == 1)
		{
			return 1;
		}
			
		return Fibonachi(n - 1) + Fibonachi(n - 2);
    }
}