📘 رفع واداره الملفات واتلخزين الداخلي
✨ المميزات العامة

⚡ دعم الرفع المجزأ (Chunked Upload) مع الاستئناف والتحقق من الأجزاء.

📤 رفع ملفات فردية ومتعددة مع جلسات رئيسية لإدارة رفع ملفات كثيرة.

❌ حذف الملفات (نهائي أو مؤقت).

📥 تنزيل مباشر أو عبر روابط مؤقتة آمنة.

🎥 بث الفيديو بجودة مختلفة + معلومات وثيمبات الفيديو.

📊 متابعة التقدم (Progress) للجلسات النشطة.

🔎 التحقق من وجود الملفات وإدارة بياناتها.

📂 جدول الـ APIs

| المجموعة                  | HTTP Method | Endpoint                                                            | الوصف                                       |
| ------------------------- | ----------- | ------------------------------------------------------------------- | ------------------------------------------- |
| **File Upload (Chunked)** | POST        | `/api/v1/FileUpload/create-session`                                 | إنشاء جلسة رفع مجزأة                        |
|                           | POST        | `/api/v1/FileUpload/merge`                                          | دمج جميع الأجزاء المرفوعة إلى ملف نهائي     |
|                           | POST        | `/api/v1/FileUpload/parallel-upload`                                | رفع عدة ملفات في وقت واحد                   |
|                           | PATCH       | `/api/v1/FileUpload/update-session`                                 | تحديث بيانات جلسة رفع مجزأة                 |
|                           | POST        | `/api/v1/FileUpload/verify-integrity`                               | التحقق من سلامة الأجزاء المرفوعة            |
|                           | GET         | `/api/v1/FileUpload/active-sessions`                                | الحصول على جميع الجلسات النشطة              |
|                           | GET         | `/api/v1/FileUpload/session/{sessionId}`                            | استرجاع تفاصيل جلسة معينة                   |
|                           | GET         | `/api/v1/FileUpload/progress/{sessionId}`                           | عرض نسبة التقدم في رفع الملف                |
| **File Management**       | POST        | `/api/v1/FileManagement/upload`                                     | رفع ملف فردي (غير مجزأ)                     |
|                           | POST        | `/api/v1/FileManagement/bulk-upload`                                | رفع أكثر من ملف دفعة واحدة                  |
|                           | POST        | `/api/v1/FileManagement/master-session`                             | إنشاء Master Session لرفع ملفات متعددة      |
|                           | POST        | `/api/v1/FileManagement/complete-master-session/{masterSessionId}`  | إنهاء الجلسة الرئيسية بعد اكتمال الرفع      |
|                           | DELETE      | `/api/v1/FileManagement/hard-delete`                                | حذف الملف نهائيًا من النظام                 |
|                           | DELETE      | `/api/v1/FileManagement/soft-delete`                                | حذف (إخفاء) ملف بشكل مؤقت                   |
|                           | PUT         | `/api/v1/FileManagement/update`                                     | تحديث بيانات أو محتوى الملف                 |
|                           | GET         | `/api/v1/FileManagement/download/{fileId}`                          | تنزيل ملف مباشر من السيرفر                  |
|                           | GET         | `/api/v1/FileManagement/download-url/{fileId}`                      | الحصول على رابط تنزيل مؤقت وآمن             |
|                           | GET         | `/api/v1/FileManagement/info/{fileId}?includeAccessInfo=true/false` | تفاصيل ملف مع خيار معلومات الوصول           |
|                           | GET         | `/api/v1/FileManagement/exists/{fileId}`                            | التحقق مما إذا كان الملف موجودًا            |
|                           | GET         | `/api/v1/FileManagement/stream-video/{fileId}?quality=720p`         | بث الفيديو مع دعم **Range Requests**        |
|                           | GET         | `/api/v1/FileManagement/video-info/{fileId}`                        | الحصول على بيانات الفيديو (المدة، الترميز…) |
|                           | GET         | `/api/v1/FileManagement/video-thumbnails/{videoFileId}`             | استرجاع ثيمبات (Thumbnails) للفيديو         |
