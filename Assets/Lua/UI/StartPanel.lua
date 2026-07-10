StartPanel = {}

StartPanel.btnStart = nil
StartPanel.btnContinue = nil
StartPanel.btnQuit = nil

function StartPanel:OnShow(panel)
    -- 寻找控件
    self.btnStart = panel:FindButton("btnStart")
    self.btnContinue = panel:FindButton("btnContinue")
    self.btnQuit = panel:FindButton("btnQuit")

    panel:AddButtonListener(self.btnStart, function ()
        print("点击了开始按钮")
    end)
    panel:AddButtonListener(self.btnContinue, function ()
        print("点击了继续按钮")
    end)
    panel:AddButtonListener(self.btnQuit, function ()
        print("点击了退出按钮")
    end)
end
