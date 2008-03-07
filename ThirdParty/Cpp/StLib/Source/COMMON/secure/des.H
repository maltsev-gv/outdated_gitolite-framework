#ifndef _DES_H_
#define _DES_H_

#define STATIC_CONST static const
#define STATIC_FUNCT static

#define NAME_ENCODE encode
#define NAME_DECODE decode

#ifdef __cplusplus
extern "C" {
#endif /* __cplusplus */

void NAME_ENCODE(
     unsigned char *in,
     unsigned char *key,
     unsigned char *out_data);

void NAME_DECODE(
     unsigned char *in,
     unsigned char *key,
     unsigned char *out_data);

#ifdef __cplusplus
}
#endif /* __cplusplus */
#endif