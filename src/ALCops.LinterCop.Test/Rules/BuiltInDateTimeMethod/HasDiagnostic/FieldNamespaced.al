namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(MyTable."My DateTime")|];
        MyTime := [|DT2Time(MyTable."My DateTime")|];
        MyInteger := [|Date2DMY(MyTable."My Date", 1)|];
        MyInteger := [|Date2DWY(MyTable."My Date", 2)|];
        Evaluate(MyInteger, [|Format(MyTable."My Time", 0, '<HOURS24>')|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }
}
