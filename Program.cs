namespace Assignment06oppSession2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // a) الفرق بين الـ class والـ struct:
            // 1- النوع والميموري: الـ class نوع Reference Type (الobject في الHeap والreference في ال Stack)،
            //    أما الstruct نوع Value Type (البيانات نفسها بتتخزن مباشرة في الـ Stack).
            // 2- النسخ (Copying): في الـ class النسخ بينسخ العنوان (Reference) فالتعديل من متغير بيسمع في التاني،
            //    أما في ال struct النسخ بينسخ البيانات نفسها (Copy by Value) فكل نسخة مستقلة عن الأصل.
            // 3- الوراثة (Inheritance): الـ class بيدعم الـ Inheritance، أما الـ struct مبيدعمش الـ Inheritance.
            // 4- القيمة الافتراضية: الـ class بياخد null افتراضياً، أما الـ struct مبيقبلش null (إلا لو Nullable بـ ?).
            // 5- ال Constructor: في الـ class لو عملت user-defined constructor الكومبايلر بيشيل ال parameterless constructor،
            //    أما في الstruct دايماً بيكون فيه parameterless constructor.

            // b) ليه ال classes أنسب من الـ structs للتطبيقات الكبيرة؟
            // 1- بتدعم الInheritance و Polymorphism، وده أساسي في التطبيقات الكبيرة لإعادة استخدام الكود وتنظيم العلاقات بين الكلاسات.
            // 2- أداء وميموري أحسن للبيانات الكبيرة: الـ Stack مساحته صغيرة
            //    أما الـ class بيتخزن في ال Heap الكبير وبيتنقل بـ reference صغير (4 أو 8 بايت بس).
            // 3- مشاركة نفس ال Object (Shared Reference): في الأنظمة الكبيرة بنحتاج أكتر من مكان يعدّل على نفس الـ object، وده بيحصل طبيعي مع الـ class.

            #endregion


            #region Question 2
            // a) الParent (Base) class هو: Shipment
            // b) الChild (Derived) class هو: ExpressShipment
            // c) الmembers اللي ExpressShipment بيرثها:
            //    بيرث الproperty اللي اسمها TrackingCode من Shipment
            //    (وكمان بيرث ال methods الأساسية من object زي ToString(), Equals(), GetHashCode(), GetType()).
            // d) ليه ال Inheritance أحسن من تكرار نفس الكود في كذا class؟
            //    1- إعادة استخدام الكود (Code Reusability): بنكتب الخصائص والـ methods المشتركة مرة واحدة بس في الـ Parent، وكل الـ Child classes بتاخدها جاهزة من غير تكرار.
            //    2- سهولة الصيانة والتعديل (Maintainability): لو احتاجنا نعدّل قاعدة أو نصلّح غلطة في حاجة مشتركة بنعدّلها في مكان واحد (Shipment) والتعديل بيسمّع في كل الكلاسات الوارثة أوتوماتيك.
            //    3- التنظيم ودعم الـ Polymorphism: نقدر نجمع كل أنواع الشحنات في array واحدة من نوع Shipment[] ونوسع المشروع بسهولة لو ضفنا نوع شحنة جديد  بعد كدا


            #endregion

        }
    }
}
