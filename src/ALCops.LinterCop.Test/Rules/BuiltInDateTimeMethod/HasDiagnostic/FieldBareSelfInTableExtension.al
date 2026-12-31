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

tableextension 50100 MyTableExtension extends MyTable
{
    trigger OnBeforeInsert()
    var
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date("My DateTime")|];
        MyTime := [|DT2Time("My DateTime")|];
        MyInteger := [|Date2DMY("My Date", 1)|];
        MyInteger := [|Date2DWY("My Date", 2)|];
        Evaluate(MyInteger, [|Format("My Time", 0, '<HOURS24>')|]);
    end;

    procedure MyProcedure()
    var
        MyDate: Date;
        MyTime: Time;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date("My DateTime")|];
        MyTime := [|DT2Time("My DateTime")|];
        MyInteger := [|Date2DMY("My Date", 1)|];
        MyInteger := [|Date2DWY("My Date", 2)|];
        Evaluate(MyInteger, [|Format("My Time", 0, '<HOURS24>')|]);
    end;
}
