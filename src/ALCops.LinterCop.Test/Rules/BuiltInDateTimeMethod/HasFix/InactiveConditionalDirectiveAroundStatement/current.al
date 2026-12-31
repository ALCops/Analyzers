codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#if CLEAN25
        MyInteger := 0;
#endif
        MyInteger := [|Date2DMY(MyDate, 1)|];
#if CLEAN25
        MyInteger := 0;
#endif
    end;
}
