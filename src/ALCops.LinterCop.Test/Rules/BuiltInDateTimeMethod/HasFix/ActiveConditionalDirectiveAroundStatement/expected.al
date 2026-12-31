codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
#if not CLEAN25
        MyInteger := MyDate.Day();
#endif
    end;
}
