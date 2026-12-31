codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
            // Operand
            MyDate, // Day
            1)|];
    end;
}
