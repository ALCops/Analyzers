codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := 
            // Operand
            MyDate.Day() // Day
            ;
    end;
}
