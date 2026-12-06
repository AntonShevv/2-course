// Combi.cpp      
#include "stdafx.h"
#define NINF  ((short)0x8000)
namespace combi
{
    subset::subset(short n)
    {
        this->n = n;
        this->sset = new short[n];
        this->reset();
    };
    void  subset::reset()
    {
        this->sn = 0;
        this->mask = 0;
    };
    short subset::getfirst()
    {
        __int64 buf = this->mask;
        this->sn = 0;
        for (short i = 0; i < n; i++)
        {
            if (buf & 0x1) this->sset[this->sn++] = i;
            buf >>= 1;
        }
        return this->sn;
    };
    short subset::getnext()
    {
        int rc = -1;
        this->sn = 0;
        if (++this->mask < this->count()) rc = getfirst();
        return rc;
    };
    short subset::ntx(short i)
    {
        return  this->sset[i];
    };
    unsigned __int64 subset::count()
    {
        return (unsigned __int64)(1 << this->n);
    };
    permutation::permutation(short n)
    {
        this->n = n;
        this->sset = new short[n];
        this->dart = new bool[n];
        this->reset();
    };
    void  permutation::reset()
    {
        this->getfirst();
    };
    __int64  permutation::getfirst()
    {
        this->np = 0;
        for (int i = 0; i < this->n; i++)
        {
            this->sset[i] = i; this->dart[i] = L;
        };
        return  (this->n > 0) ? this->np : -1;
    };
    __int64  permutation::getnext()   // 
    {
        __int64 rc = -1;
        short maxm = NINF, idx = -1;
        for (int i = 0; i < this->n; i++)
        {
            if (i > 0 &&
                this->dart[i] == L &&
                this->sset[i] > this->sset[i - 1] &&
                maxm < this->sset[i])  maxm = this->sset[idx = i];
            if (i < (this->n - 1) &&
                this->dart[i] == R &&
                this->sset[i] > this->sset[i + 1] &&
                maxm < this->sset[i])  maxm = this->sset[idx = i];
        };
        if (idx >= 0)
        {
            std::swap(this->sset[idx],
                this->sset[idx + (this->dart[idx] == L ? -1 : 1)]);
            std::swap(this->dart[idx],
                this->dart[idx + (this->dart[idx] == L ? -1 : 1)]);
            for (int i = 0; i < this->n; i++)
                if (this->sset[i] > maxm) this->dart[i] = !this->dart[i];
            rc = ++this->np;
        }
        return rc;
    };
    short permutation::ntx(short i) { return  this->sset[i]; };
    unsigned __int64 fact(unsigned __int64 x) { return (x == 0) ? 1 : (x * fact(x - 1)); };
    unsigned __int64 permutation::count() const { return fact(this->n); };
};
