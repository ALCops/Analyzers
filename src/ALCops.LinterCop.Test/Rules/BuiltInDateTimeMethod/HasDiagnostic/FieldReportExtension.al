report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }

    requestpage
    {
        layout
        {
            area(Content) { }
        }
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            var
                MyDate: Date;
                MyTime: Time;
                MyInteger: Integer;
            begin
                MyDate := [|DT2Date(MyDataItem."My DateTime")|];
                MyTime := [|DT2Time(MyDataItem."My DateTime")|];
                MyInteger := [|Date2DMY(MyDataItem."My Date", 1)|];
                MyInteger := [|Date2DWY(MyDataItem."My Date", 2)|];
                Evaluate(MyInteger, [|Format(MyDataItem."My Time", 0, '<HOURS24>')|]);
            end;
        }
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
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
        }
    }

    requestpage
    {
        layout
        {
            addlast(Content)
            {
                field(VariableControl; [|DT2Date(MyRecord."My DateTime")|]) { }
                field(DataItemControl; [|DT2Date(MyDataItem."My DateTime")|]) { }
                field(AddedDataItemControl; [|DT2Date(MyAddedDataItem."My DateTime")|]) { }
            }
        }
    }

    var
        MyRecord: Record MyTable;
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
