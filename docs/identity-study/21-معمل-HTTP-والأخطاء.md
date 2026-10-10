# معمل: 401 vs 403 vs 404 على Identity

## السيناريوهات

| # | اللي تعمله | المتوقع | ليه |
|---|------------|---------|-----|
| 1 | GET `/identity/me` بدون Bearer | 401 | مفيش authentication |
| 2 | Bearer expired | 401 | exp passed |
| 3 | Bearer valid، مفيش user في DB | **404** | Auth OK — resource local missing |
| 4 | GET `/products` valid token | 200 **حالياً** | مفيش policy Catalog:Read |
| 5 | (مستقبل) token بدون permission | **403** | بعد policies |

## درس

404 على `/me` **مش** «باسwoord غلط» — غالباً **مفيش sync** DB (social JIT ناقص).

## ملاحظاتي

_(فاضي)_
