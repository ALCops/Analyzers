codeunit 50100 MyTestCodeunit
{
    Subtype = Test;

    [Test]
    procedure MyTest()
    var
        MyTestPage: TestPage MyPage;
        [|SetMode|]: Option "None","Allow deletion",Match;
        [|AssertMode|]: Option "None","Allow deletion",Match;
        [|PartMode|]: Option "None","Allow deletion",Match;
    begin
        MyTestPage.Mode.SetValue(SetMode);
        MyTestPage.Mode.AssertEquals(AssertMode);
        MyTestPage.Lines.LineMode.SetValue(PartMode);
    end;

    [RequestPageHandler]
    procedure MyRequestPageHandler(var MyRequestPage: TestRequestPage MyRequestReport)
    var
        [|RequestPageMode|]: Option "None","Allow deletion",Match;
    begin
        MyRequestPage.RequestMode.SetValue(RequestPageMode);
    end;
}

table 50150 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Mode; Integer) { }
    }
}

page 50150 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(Mode; Rec.Mode) { }
            part(Lines; MyLines) { }
        }
    }
}

page 50151 MyLines
{
    PageType = ListPart;
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(LineMode; Rec.Mode) { }
        }
    }
}

report 50151 MyRequestReport
{
    ProcessingOnly = true;

    requestpage
    {
        layout
        {
            area(Content)
            {
                field(RequestMode; RequestMode) { }
            }
        }
    }

    var
        RequestMode: Integer;
}
