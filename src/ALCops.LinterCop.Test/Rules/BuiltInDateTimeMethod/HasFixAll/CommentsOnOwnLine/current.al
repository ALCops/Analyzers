codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date)
    var
        MyInteger: Integer;
    begin
        MyInteger := [|Date2DMY(
            // Operand
            MyDate, 1 // Day
)|];
        MyInteger := [|Date2DMY(
            /// Operand
            MyDate, 1 /// Day
)|];
        MyInteger := [|Date2DMY(
            /* Operand */
            MyDate, 1 /* Day */
)|];
        MyInteger := [|Date2DMY(
            /** Operand */
            MyDate, 1 /** Day */
)|];
    end;
}
