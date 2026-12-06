# Library Management System

> A C# console application demonstrating object-oriented programming through a simple library management workflow.

**Stack:** C# · .NET 8 · Console application  
**Project type:** University coursework (IPG203)

## Features

- Manage books, magazines, and digital books.
- Borrow and return library items and calculate overdue fees.
- Demonstrate interfaces, abstract classes, inheritance, polymorphism, encapsulation, delegates, and events.

## Getting started

Requires the .NET 8 SDK.

```bash
dotnet run
```

## Arabic documentation

The original course documentation follows.

## نظام مكتبة - وظيفة مقرر IPG203

هذا المشروع هو تطبيق Console بسيط بلغة C# لمقرر التصميم والبرمجة غرضية التوجه IPG203.
فكرة المشروع هي بناء نظام مكتبة صغير يوضح مبادئ البرمجة غرضية التوجه من خلال مثال عملي قابل للتشغيل.

## معلومات الطالب

- اسم الطالب: `hussam_190311`
- الصف: `c1`
- المقرر: IPG203 - التصميم والبرمجة غرضية التوجه

## طريقة تشغيل المشروع

من داخل مجلد المشروع شغل الأمر:

```bash
dotnet run
```

## فكرة المشروع

يحتوي النظام على عناصر مكتبة مختلفة مثل كتاب، مجلة، وكتاب رقمي.
يمكن استعارة العناصر وإرجاعها، كما يتم حساب غرامة التأخير وإظهار رسائل تنبيه عند حدوث عمليات مهمة.

## مبادئ OOP المطبقة

- الواجهة Interface: موجودة باسم `ILibraryItem`.
- الصف المجرد Abstract Class: موجود باسم `LibraryItem`.
- الوراثة Inheritance: الصفوف `Book`, `Magazine`, `DigitalBook` ترث من `LibraryItem`.
- تعدد الأشكال Polymorphism: الصف `Library` يتعامل مع العناصر من خلال `List<LibraryItem>`.
- التغليف Encapsulation: الحقول معرفة `private` ويتم الوصول إليها من خلال Properties.
- التفويض والأحداث Delegates & Events: تم استخدام `LibraryNotificationHandler` و `LibraryNotification`.
- الفئة الساكنة Static Class: موجودة باسم `LibraryValidator`.
- الخاصية الساكنة Static Property: موجودة باسم `LibraryItem.TotalItems`.

## ملاحظات

الكود منظم في مجلدات واضحة:

- `Models`: الصفوف الأساسية وعناصر المكتبة.
- `Services`: فئة إدارة المكتبة والحدث.
- `Utilities`: فئة التحقق من صحة البيانات.

عند تشغيل البرنامج تظهر تجربة عملية توضح إضافة العناصر، الاستعارة، الإرجاع، حساب الغرامة، ورسائل الحدث.
