codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date)
    var
        MyInteger: Integer;
    begin
        MyInteger := // Operand
            MyDate.Day() // Day
 ;
        MyInteger := /// Operand
            MyDate.Day() /// Day
 ;
        MyInteger := /* Operand */
            MyDate.Day() /* Day */
 ;
        MyInteger := /** Operand */
            MyDate.Day() /** Day */
 ;
    end;
}
