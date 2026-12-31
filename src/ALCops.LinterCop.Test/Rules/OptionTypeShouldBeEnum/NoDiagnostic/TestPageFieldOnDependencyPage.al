codeunit 50100 MyTestCodeunit
{
    Subtype = Test;

    [Test]
    procedure MyTest()
    var
        MyTestPage: TestPage "Dep Page";
        [|SetMode|]: Option "None","Allow deletion",Match;
        [|AssertMode|]: Option "None","Allow deletion",Match;
        [|PartMode|]: Option "None","Allow deletion",Match;
    begin
        MyTestPage.Mode.SetValue(SetMode);
        MyTestPage.Mode.AssertEquals(AssertMode);
        MyTestPage.Lines.LineMode.SetValue(PartMode);
    end;

    [RequestPageHandler]
    procedure MyRequestPageHandler(var MyRequestPage: TestRequestPage "Dep Request Report")
    var
        [|RequestPageMode|]: Option "None","Allow deletion",Match;
    begin
        MyRequestPage.RequestMode.SetValue(RequestPageMode);
    end;
}
