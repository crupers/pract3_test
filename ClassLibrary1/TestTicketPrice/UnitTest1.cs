using Newtonsoft.Json.Linq;
using CinemaTicketSystem;
using Xunit;
namespace TestTicketPrice
{
    public class UnitTest1
    {
        //  TicketRequest request = new TicketRequest(); возраст, вип? студент? день, время сеанса

        // TicketPriceCalculator p = new TicketPriceCalculator(); рассчитывает стоимость билета с учетов возраста, скидок , дня недели и vip статус

        [Theory]
        [InlineData(-1)]    
        [InlineData(121)]  
        public void CalculatePrice_ShouldThrowArgumentRangeException(int invalidAge)
        {
         
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = invalidAge,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

           
            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculatePrice(request));
        }

        [Theory]
        [InlineData(0)]    
        [InlineData(120)] 
        public void CalculatePrice_ShouldNotThrowExceptio(int validAge)
        {
          
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = validAge,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

           
            var exception = Record.Exception(() => calculator.CalculatePrice(request));
            Assert.Null(exception);
        }
        [Fact]
        // обычный билет без скидо


        public void CalculatePrice_ShouldReturnBasePrice_ForAdultWithNoDiscounts()
        {
       
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 40,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

        
            var result = calculator.CalculatePrice(request);

          
            Assert.Equal(300, result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(5)]
        public void CalculatePrice_ChildUnder6(int age)      // дети до 6 лет
        {
            
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

           
            var result = calculator.CalculatePrice(request);

           
            Assert.Equal(0, result);
        }



        [Theory]
        [InlineData(6)]
        [InlineData(10)]
        [InlineData(17)]
        public void CalculatePrice_ShouldApplyChildDiscount_ForAges6To17(int age)   //  40% скидка (БАГ РЕПОРТ)
        {
     
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            
            var result = calculator.CalculatePrice(request);

            Assert.Equal(180, result);
        }
        [Theory]
        [InlineData(18)]
        [InlineData(20)]
        [InlineData(25)]

        public void CalculatePrice_ShouldApplyStudentDiscount_ForStudentsAges18To25(int age)  // 20% скидка
        {
        
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var result = calculator.CalculatePrice(request);       
            Assert.Equal(240, result);
        }
        [Theory]
        [InlineData(65)]
        [InlineData(80)]
        [InlineData(120)] 
        public void CalculatePrice_ShouldApplyPensionerDiscount_ForAges65AndAbove(int age)  //  50% для пенсионеров (БАГ РЕПОРТ)
        {
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

           
            var result = calculator.CalculatePrice(request);

            
            Assert.Equal(150, result);
        }
        [Fact]
      
      
      
        public void CalculatePrice_ShouldApplyWednesdayDiscount()  //30% по средам
        {
         
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

       
            var result = calculator.CalculatePrice(request);     
            Assert.Equal(210, result);
        }
        [Theory]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(11)]
        public void CalculatePrice_ShouldApplyMorningDiscount_ForSessionsBefore1200(int hour)
        {// 15% 
          
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(hour, 0, 0)
            };

        
            var result = calculator.CalculatePrice(request);

        
            Assert.Equal(255m, result);
        }
        [Fact]     
        public void CalculatePrice_ShouldApplyVipSurcharge_ForVipTicket() // VIP 100%
        {
      
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

         
            var result = calculator.CalculatePrice(request);

            
            Assert.Equal(600m, result);
        }
        [Theory]
        [InlineData(10, DayOfWeek.Wednesday, false, 15, 180)] //  (БАГ РЕПОРТЫ)
        [InlineData(70, DayOfWeek.Wednesday, false, 15, 150)] 
        [InlineData(20, DayOfWeek.Wednesday, true, 15, 210)] // Среда 30% > студент 20% // ВЕРНЫЙ ТЕСТ
        [InlineData(10, DayOfWeek.Wednesday, false, 10, 180)]
        [InlineData(70, DayOfWeek.Wednesday, false, 10, 150)] 
      
       
        public void CalculatePrice_ShouldApplyMaxDiscount_WhenMultipleDiscountsApply(
         int age, DayOfWeek day, bool isStudent, int hour, decimal expectedPrice)
        {
       
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = isStudent,
                IsVip = false,
                Day = day,
                SessionTime = new TimeSpan(hour, 0, 0)
            };

           
            var result = calculator.CalculatePrice(request);
            Assert.Equal(expectedPrice, result);
        }
        [Theory]
        [InlineData(17, true, 240)]
        [InlineData(18, true, 240)] 
        [InlineData(25, true, 240)] 
        [InlineData(26, true, 300)] 
        public void CalculatePrice_ShouldHandleStudentAgeBoundaries(int age, bool isStudent, decimal expectedPrice)
        {
            
            var calculator = new TicketPriceCalculator();
            var request = new TicketRequest
            {
                Age = age,
                IsStudent = isStudent,
                IsVip = false,
                Day = DayOfWeek.Tuesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };   
            var result = calculator.CalculatePrice(request);
            Assert.Equal(expectedPrice, result);
        }
    }
}