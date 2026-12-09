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

            #region Question 6
            // 6 - Build a Console Application 

            // 1 & 2. Create a DeliveryCenter and read the center name from the user
            string centerName = ReadRequiredString("Enter Delivery Center Name: ");
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine();

            // 3 & 6. Read data for StandardShipment and create it
            Console.WriteLine("--- Enter Standard Shipment Data ---");
            string stdCode = ReadRequiredString("Tracking Code: ");
            string stdDesc = ReadRequiredString("Description: ");
            decimal stdWeight = ReadPositiveDecimal("Weight: ");
            decimal stdFee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress stdAddress = ReadAddress();
            StandardShipment standardShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee, stdAddress);
            Console.WriteLine();

            // 4 & 6. Read data for ExpressShipment and create it
            Console.WriteLine("--- Enter Express Shipment Data ---");
            string expCode = ReadRequiredString("Tracking Code: ");
            string expDesc = ReadRequiredString("Description: ");
            decimal expWeight = ReadPositiveDecimal("Weight: ");
            decimal expFee = ReadPositiveDecimal("Delivery Fee: ");
            decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");
            DeliveryAddress expAddress = ReadAddress();
            ExpressShipment expressShipment = new ExpressShipment(expCode, expDesc, expWeight, expFee, expAddress, extraFee);
            Console.WriteLine();

            // 5 & 6. Read data for InternationalShipment and create it
            Console.WriteLine("--- Enter International Shipment Data ---");
            string intlCode = ReadRequiredString("Tracking Code: ");
            string intlDesc = ReadRequiredString("Description: ");
            decimal intlWeight = ReadPositiveDecimal("Weight: ");
            decimal intlFee = ReadPositiveDecimal("Delivery Fee: ");
            string destCountry = ReadRequiredString("Destination Country: ");
            decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");
            DeliveryAddress intlAddress = ReadAddress();
            InternationalShipment internationalShipment = new InternationalShipment(intlCode, intlDesc, intlWeight, intlFee, intlAddress, destCountry, customsFee);
            Console.WriteLine();

            // 7. Add the shipments to the delivery center
            if (center.AddShipment(standardShipment))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(expressShipment))
                Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(internationalShipment))
                Console.WriteLine("Shipment Added Successfully.");
            Console.WriteLine();

            // 8. Print all shipments
            center.PrintAllShipments();
            Console.WriteLine();

            // 9. Search for a shipment using the tracking code indexer
            string searchCode = ReadRequiredString("Enter Tracking Code to Search: ");
            Shipment? foundShipment = center[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            // 10. Remove one shipment using its tracking code
            string removeCode = ReadRequiredString("Enter Tracking Code to Remove: ");
            bool isRemoved = center.RemoveShipment(removeCode);
            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            // 11. Print the remaining shipments
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            center.PrintAllShipments();

            static string ReadRequiredString(string prompt)
            {
                string input;
                bool isValid;
                do
                {
                    Console.Write(prompt);
                    input = Console.ReadLine() ?? "";
                    isValid = !string.IsNullOrWhiteSpace(input);
                } while (!isValid);
                return input;
            }

            static decimal ReadPositiveDecimal(string prompt)
            {
                decimal value;
                bool isValid;
                do
                {
                    Console.Write(prompt);
                    isValid = decimal.TryParse(Console.ReadLine(), out value);
                } while (!isValid || value <= 0);
                return value;
            }

            static decimal ReadNonNegativeDecimal(string prompt)
            {
                decimal value;
                bool isValid;
                do
                {
                    Console.Write(prompt);
                    isValid = decimal.TryParse(Console.ReadLine(), out value);
                } while (!isValid || value < 0);
                return value;
            }

            static int ReadPositiveInt(string prompt)
            {
                int value;
                bool isValid;
                do
                {
                    Console.Write(prompt);
                    isValid = int.TryParse(Console.ReadLine(), out value);
                } while (!isValid || value <= 0);
                return value;
            }

            static DeliveryAddress ReadAddress()
            {
                string city = ReadRequiredString("City: ");
                string street = ReadRequiredString("Street: ");
                int buildingNumber = ReadPositiveInt("Building Number: ");
                return new DeliveryAddress(city, street, buildingNumber);
            }
            #endregion
        }
    }
}
