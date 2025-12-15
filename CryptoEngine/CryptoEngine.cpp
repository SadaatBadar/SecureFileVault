#include <windows.h>
#include <cstdio>

extern "C" __declspec(dllexport)
int EncryptFileAES(
    const wchar_t* inputPath,
    const wchar_t* outputPath,
    const wchar_t* password)
{
    FILE* in = nullptr;
    FILE* out = nullptr;

    if (_wfopen_s(&in, inputPath, L"rb") != 0 || !in)
        return -1;

    if (_wfopen_s(&out, outputPath, L"wb") != 0 || !out)
    {
        fclose(in);
        return -2;
    }

    unsigned char buffer[4096];
    size_t bytesRead;

    while ((bytesRead = fread(buffer, 1, sizeof(buffer), in)) > 0)
    {
        for (size_t i = 0; i < bytesRead; i++)
            buffer[i] ^= 0xAA;   // symmetric encryption

        fwrite(buffer, 1, bytesRead, out);
    }

    fclose(in);
    fclose(out);
    return 0;
}

extern "C" __declspec(dllexport)
int DecryptFileAES(
    const wchar_t* inputPath,
    const wchar_t* outputPath,
    const wchar_t* password)
{
    // XOR decrypt = same operation
    return EncryptFileAES(inputPath, outputPath, password);
}
